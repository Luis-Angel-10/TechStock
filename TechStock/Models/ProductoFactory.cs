namespace TechStock.Models;

public static class ProductoFactory
{
    public static IReadOnlyList<(string Codigo, string Nombre)> Tipos { get; } =
    [
        (ProductoElectronico.Codigo, "Electrónico"),
        (Accesorio.Codigo, "Accesorio"),
        (Componente.Codigo, "Componente")
    ];

    public static ElementoInventario Crear(string codigoTipo) => codigoTipo switch
    {
        ProductoElectronico.Codigo => new ProductoElectronico(),
        Accesorio.Codigo => new Accesorio(),
        Componente.Codigo => new Componente(),
        _ => throw new ArgumentException($"Tipo de producto desconocido: {codigoTipo}")
    };

    public static string CodigoDesdeNombre(string nombre) =>
        Tipos.First(t => t.Nombre == nombre).Codigo;

    public static string NombreDesdeCodigo(string codigo) =>
        Tipos.First(t => t.Codigo == codigo).Nombre;
}
