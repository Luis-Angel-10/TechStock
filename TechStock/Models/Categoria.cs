namespace TechStock.Models;

public class Categoria : EntidadBase
{
    public const int LongitudMaximaNombre = 80;
    public const int LongitudMaximaDescripcion = 250;

    private string _nombre = string.Empty;
    private string _descripcion = string.Empty;
    private int _cantidadProductos;

    public string Nombre
    {
        get => _nombre;
        set
        {
            var texto = value?.Trim() ?? string.Empty;
            if (texto.Length == 0)
                throw new ArgumentException("El nombre de la categoría es obligatorio.");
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

    public int CantidadProductos
    {
        get => _cantidadProductos;
        set
        {
            if (value < 0)
                throw new ArgumentException("La cantidad de productos no puede ser negativa.");
            _cantidadProductos = value;
        }
    }

    public bool TieneProductos => CantidadProductos > 0;

    public override string Describir() => $"{Nombre} ({CantidadProductos} productos)";

    public override IReadOnlyList<string> Validar()
    {
        var errores = new List<string>();
        if (string.IsNullOrWhiteSpace(Nombre))
            errores.Add("El nombre de la categoría es obligatorio.");
        return errores;
    }
}
