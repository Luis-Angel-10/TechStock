using MySqlConnector;
using TechStock.Models;

namespace TechStock.API.Data;

public class ReporteRepositorio
{
    private readonly BaseDatos _bd;

    public ReporteRepositorio(BaseDatos baseDatos)
    {
        _bd = baseDatos;
    }

    public Task<List<ProductoCategoriaReporte>> ObtenerProductosConCategoriaAsync() =>
        _bd.ConsultarAsync(ConsultasJoin.ProductosConCategoria, MapearProductoCategoria);

    public Task<List<ResumenCategoriaReporte>> ObtenerResumenPorCategoriaAsync() =>
        _bd.ConsultarAsync(ConsultasJoin.ResumenPorCategoria, MapearResumen);

    private static ProductoCategoriaReporte MapearProductoCategoria(MySqlDataReader lector) => new()
    {
        Id = lector.GetInt32("id"),
        Producto = lector.GetString("producto"),
        Tipo = ProductoFactory.NombreDesdeCodigo(lector.GetString("tipo")),
        Categoria = lector.GetString("categoria"),
        Precio = lector.GetDecimal("precio"),
        Existencias = lector.GetInt32("existencias"),
        ValorInventario = lector.GetDecimal("valor_inventario")
    };

    private static ResumenCategoriaReporte MapearResumen(MySqlDataReader lector) => new()
    {
        CategoriaId = lector.GetInt32("id"),
        Categoria = lector.GetString("categoria"),
        TotalProductos = Convert.ToInt32(lector.GetValue(lector.GetOrdinal("total_productos"))),
        TotalExistencias = Convert.ToInt32(lector.GetValue(lector.GetOrdinal("total_existencias"))),
        ValorInventario = Convert.ToDecimal(lector.GetValue(lector.GetOrdinal("valor_inventario"))),
        PrecioPromedio = decimal.Round(Convert.ToDecimal(lector.GetValue(lector.GetOrdinal("precio_promedio"))), 2)
    };
}
