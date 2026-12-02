using MySqlConnector;
using TechStock.Models;

namespace TechStock.API.Data;

public class MovimientoRepositorio : RepositorioBase<MovimientoInventario>
{
    public MovimientoRepositorio(BaseDatos baseDatos) : base(baseDatos)
    {
    }

    protected override string Tabla => "movimientos_inventario";

    protected override string ConsultaBase => ConsultasJoin.MovimientosDetallados;

    protected override string ColumnaId => "m.id";

    protected override string OrdenPredeterminado => ConsultasJoin.OrdenMovimientos;

    public Task<List<MovimientoInventario>> ObtenerPorProductoAsync(int productoId) =>
        Bd.ConsultarAsync(
            $"{ConsultaBase} WHERE m.producto_id = @producto_id ORDER BY {OrdenPredeterminado}",
            Mapear,
            new MySqlParameter("@producto_id", productoId));

    protected override MovimientoInventario Mapear(MySqlDataReader lector) => new()
    {
        Id = lector.GetInt32("id"),
        ProductoId = lector.GetInt32("producto_id"),
        Tipo = lector.GetString("tipo"),
        Cantidad = lector.GetInt32("cantidad"),
        Motivo = lector.TextoONulo("motivo"),
        Fecha = lector.GetDateTime("fecha"),
        NombreProducto = lector.GetString("nombre_producto"),
        NombreCategoria = lector.GetString("nombre_categoria")
    };

    protected override Task<int> InsertarAsync(MovimientoInventario movimiento) =>
        Bd.EjecutarEnTransaccionAsync(async (conexion, transaccion) =>
        {
            await using var actualizar = BaseDatos.CrearComando(conexion, transaccion, """
                UPDATE productos
                SET existencias = existencias + @variacion
                WHERE id = @producto_id AND existencias + @variacion >= 0
                """,
                new MySqlParameter("@variacion", movimiento.Variacion),
                new MySqlParameter("@producto_id", movimiento.ProductoId));

            if (await actualizar.ExecuteNonQueryAsync() == 0)
                throw new InvalidOperationException("No hay existencias suficientes o el producto ya no existe.");

            return await InsertarMovimientoAsync(conexion, transaccion, movimiento);
        });

    protected override Task ActualizarAsync(MovimientoInventario movimiento) =>
        throw new InvalidOperationException(
            "Los movimientos de inventario no se modifican. Registre un movimiento contrario para corregirlo.");

    public override Task<bool> EliminarAsync(int id) =>
        throw new InvalidOperationException(
            "Los movimientos de inventario no se eliminan individualmente para conservar el historial.");

    public static async Task<int> InsertarMovimientoAsync(MySqlConnection conexion, MySqlTransaction transaccion,
        MovimientoInventario movimiento)
    {
        await using var comando = BaseDatos.CrearComando(conexion, transaccion, """
            INSERT INTO movimientos_inventario (producto_id, tipo, cantidad, motivo)
            VALUES (@producto_id, @tipo, @cantidad, @motivo);
            SELECT LAST_INSERT_ID();
            """,
            new MySqlParameter("@producto_id", movimiento.ProductoId),
            new MySqlParameter("@tipo", movimiento.Tipo),
            new MySqlParameter("@cantidad", movimiento.Cantidad),
            new MySqlParameter("@motivo", BaseDatos.ValorONulo(movimiento.Motivo)));

        return BaseDatos.ConvertirEscalar<int>(await comando.ExecuteScalarAsync());
    }
}
