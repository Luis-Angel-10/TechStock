using MySqlConnector;
using TechStock.Models;

namespace TechStock.API.Data;

public class CategoriaRepositorio : RepositorioBase<Categoria>
{
    public CategoriaRepositorio(BaseDatos baseDatos) : base(baseDatos)
    {
    }

    protected override string Tabla => "categorias";

    protected override string ConsultaBase => """
        SELECT c.id, c.nombre, c.descripcion, c.fecha_creacion,
               (SELECT COUNT(*) FROM productos p WHERE p.categoria_id = c.id) AS cantidad_productos
        FROM categorias c
        """;

    protected override string ColumnaId => "c.id";

    protected override string OrdenPredeterminado => "c.nombre";

    protected override Categoria Mapear(MySqlDataReader lector) => new()
    {
        Id = lector.GetInt32("id"),
        Nombre = lector.GetString("nombre"),
        Descripcion = lector.TextoONulo("descripcion"),
        FechaCreacion = lector.GetDateTime("fecha_creacion"),
        CantidadProductos = Convert.ToInt32(lector.GetValue(lector.GetOrdinal("cantidad_productos")))
    };

    protected override Task<int> InsertarAsync(Categoria categoria) =>
        Bd.EscalarAsync<int>("""
            INSERT INTO categorias (nombre, descripcion) VALUES (@nombre, @descripcion);
            SELECT LAST_INSERT_ID();
            """,
            new MySqlParameter("@nombre", categoria.Nombre),
            new MySqlParameter("@descripcion", BaseDatos.ValorONulo(categoria.Descripcion)));

    protected override async Task ActualizarAsync(Categoria categoria)
    {
        var filas = await Bd.EjecutarAsync(
            "UPDATE categorias SET nombre = @nombre, descripcion = @descripcion WHERE id = @id",
            new MySqlParameter("@nombre", categoria.Nombre),
            new MySqlParameter("@descripcion", BaseDatos.ValorONulo(categoria.Descripcion)),
            new MySqlParameter("@id", categoria.Id));

        if (filas == 0)
            throw new InvalidOperationException("La categoría ya no existe en la base de datos.");
    }

    public override async Task<bool> EliminarAsync(int id)
    {
        var productosAsociados = await Bd.EscalarAsync<int>(
            "SELECT COUNT(*) FROM productos WHERE categoria_id = @id",
            new MySqlParameter("@id", id));

        if (productosAsociados > 0)
            throw new InvalidOperationException(
                $"No se puede eliminar la categoría porque tiene {productosAsociados} producto(s) asociado(s).");

        return await base.EliminarAsync(id);
    }
}
