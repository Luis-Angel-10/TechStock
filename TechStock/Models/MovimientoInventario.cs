namespace TechStock.Models;

public class MovimientoInventario : EntidadBase
{
    public const string Entrada = "ENTRADA";
    public const string Salida = "SALIDA";
    public const int LongitudMaximaMotivo = 150;

    private int _productoId;
    private string _tipo = Entrada;
    private int _cantidad;
    private string _motivo = string.Empty;
    private DateTime _fecha = DateTime.Now;
    private string _nombreProducto = string.Empty;
    private string _nombreCategoria = string.Empty;

    public int ProductoId
    {
        get => _productoId;
        set
        {
            if (value <= 0)
                throw new ArgumentException("El movimiento debe pertenecer a un producto válido.");
            _productoId = value;
        }
    }

    public string Tipo
    {
        get => _tipo;
        set
        {
            if (value != Entrada && value != Salida)
                throw new ArgumentException("El tipo de movimiento debe ser ENTRADA o SALIDA.");
            _tipo = value;
        }
    }

    public int Cantidad
    {
        get => _cantidad;
        set
        {
            if (value <= 0)
                throw new ArgumentException("La cantidad debe ser mayor que cero.");
            _cantidad = value;
        }
    }

    public string Motivo
    {
        get => _motivo;
        set
        {
            var texto = value?.Trim() ?? string.Empty;
            if (texto.Length > LongitudMaximaMotivo)
                throw new ArgumentException($"El motivo no puede superar {LongitudMaximaMotivo} caracteres.");
            _motivo = texto;
        }
    }

    public DateTime Fecha
    {
        get => _fecha;
        set => _fecha = value == default ? DateTime.Now : value;
    }

    public string NombreProducto
    {
        get => _nombreProducto;
        set => _nombreProducto = value ?? string.Empty;
    }

    public string NombreCategoria
    {
        get => _nombreCategoria;
        set => _nombreCategoria = value ?? string.Empty;
    }

    public bool EsEntrada => Tipo == Entrada;

    public int Variacion => EsEntrada ? Cantidad : -Cantidad;

    public string CantidadConSigno => EsEntrada ? $"+{Cantidad}" : $"-{Cantidad}";

    public override string Describir() => $"{Tipo} de {Cantidad} pza(s) · {NombreProducto}";

    public override IReadOnlyList<string> Validar()
    {
        var errores = new List<string>();
        if (ProductoId <= 0) errores.Add("El movimiento debe pertenecer a un producto válido.");
        if (Cantidad <= 0) errores.Add("La cantidad debe ser mayor que cero.");
        return errores;
    }
}
