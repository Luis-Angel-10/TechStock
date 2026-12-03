using TechStock.Interfaces;

namespace TechStock.Models;

public abstract class ElementoInventario : EntidadBase, IInventariable
{
    public const int LongitudMaximaNombre = 120;
    public const int LongitudMaximaDescripcion = 500;
    public const decimal PrecioMaximo = 9_999_999.99m;

    private string _nombre = string.Empty;
    private string _descripcion = string.Empty;
    private decimal _precio;
    private int _existencias;
    private int _categoriaId;
    private string _nombreCategoria = string.Empty;

    public string Nombre
    {
        get => _nombre;
        set
        {
            var texto = value?.Trim() ?? string.Empty;
            if (texto.Length == 0)
                throw new ArgumentException("El nombre del producto es obligatorio.");
            if (texto.Length > LongitudMaximaNombre)
                throw new ArgumentException($"El nombre no puede superar {LongitudMaximaNombre} caracteres.");
            _nombre = texto;
        }
    }

    public string Descripcion
    {
        get => _descripcion;
        set
        {
            var texto = value?.Trim() ?? string.Empty;
            if (texto.Length > LongitudMaximaDescripcion)
                throw new ArgumentException($"La descripción no puede superar {LongitudMaximaDescripcion} caracteres.");
            _descripcion = texto;
        }
    }

    public decimal Precio
    {
        get => _precio;
        set
        {
            if (value <= 0)
                throw new ArgumentException("El precio debe ser mayor que cero.");
            if (value > PrecioMaximo)
                throw new ArgumentException("El precio excede el máximo permitido.");
            _precio = decimal.Round(value, 2);
        }
    }

    public int Existencias
    {
        get => _existencias;
        set
        {
            if (value < 0)
                throw new ArgumentException("Las existencias no pueden ser negativas.");
            _existencias = value;
        }
    }

    public int CategoriaId
    {
        get => _categoriaId;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Debe seleccionar una categoría válida.");
            _categoriaId = value;
        }
    }

    public string NombreCategoria
    {
        get => _nombreCategoria;
        set => _nombreCategoria = value?.Trim() ?? string.Empty;
    }

    public abstract string CodigoTipo { get; }

    public abstract string TipoDescripcion { get; }

    public abstract int StockMinimo { get; }

    public abstract int TiempoRevisionMs { get; }

    public abstract string ObtenerDetalleEspecifico();

    public virtual decimal CalcularValorInventario() => Precio * Existencias;

    public virtual string EvaluarStock()
    {
        if (Existencias == 0) return "Agotado";
        return RequiereReabastecimiento
            ? $"Stock bajo ({Existencias} de {StockMinimo} mínimo)"
            : "Stock suficiente";
    }

    protected abstract void ValidarDatosEspecificos(List<string> errores);

    public bool RequiereReabastecimiento => Existencias < StockMinimo;

    public void RegistrarEntrada(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad de entrada debe ser mayor que cero.");
        Existencias += cantidad;
    }

    public void RegistrarSalida(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad de salida debe ser mayor que cero.");
        if (cantidad > Existencias)
            throw new InvalidOperationException(
                $"No hay existencias suficientes. Disponibles: {Existencias}, solicitadas: {cantidad}.");
        Existencias -= cantidad;
    }

    public override IReadOnlyList<string> Validar()
    {
        var errores = new List<string>();
        if (string.IsNullOrWhiteSpace(Nombre)) errores.Add("El nombre del producto es obligatorio.");
        if (Precio <= 0) errores.Add("El precio debe ser mayor que cero.");
        if (CategoriaId <= 0) errores.Add("Debe seleccionar una categoría válida.");
        ValidarDatosEspecificos(errores);
        return errores;
    }

    public override string Describir() => $"[{TipoDescripcion}] {Nombre} · {ObtenerDetalleEspecifico()}";

    public string DetalleEspecifico => ObtenerDetalleEspecifico();
    public string EstadoStock => EvaluarStock();
    public decimal ValorInventario => CalcularValorInventario();
}
