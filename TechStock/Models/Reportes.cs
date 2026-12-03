namespace TechStock.Models;

public class ProductoCategoriaReporte
{
    public int Id { get; init; }
    public string Producto { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public string Categoria { get; init; } = string.Empty;
    public decimal Precio { get; init; }
    public int Existencias { get; init; }
    public decimal ValorInventario { get; init; }
}

public class ResumenCategoriaReporte
{
    public int CategoriaId { get; init; }
    public string Categoria { get; init; } = string.Empty;
    public int TotalProductos { get; init; }
    public int TotalExistencias { get; init; }
    public decimal ValorInventario { get; init; }
    public decimal PrecioPromedio { get; init; }
}
