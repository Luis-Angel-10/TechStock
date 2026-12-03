namespace TechStock.Models;

public class ProductoDto
{
    public int Id { get; set; }
    public int CategoriaId { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Existencias { get; set; }

    public int? GarantiaMeses { get; set; }

    public string? Compatibilidad { get; set; }

    public string? EspecificacionTecnica { get; set; }

    public DateTime? FechaCreacion { get; set; }
}

public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int CantidadProductos { get; set; }
    public DateTime? FechaCreacion { get; set; }
}

public class MovimientoDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public string? Motivo { get; set; }
    public DateTime? Fecha { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string NombreCategoria { get; set; } = string.Empty;
}

public class EstadoApiDto
{
    public string Estado { get; set; } = string.Empty;
    public string VersionMySql { get; set; } = string.Empty;
    public string BaseDatos { get; set; } = string.Empty;
    public string Entorno { get; set; } = string.Empty;
}
