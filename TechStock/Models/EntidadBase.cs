using TechStock.Interfaces;

namespace TechStock.Models;

public abstract class EntidadBase : IValidable
{
    private int _id;
    private DateTime _fechaCreacion = DateTime.Now;

    public int Id
    {
        get => _id;
        set
        {
            if (value < 0)
                throw new ArgumentException("El identificador no puede ser negativo.");
            _id = value;
        }
    }

    public DateTime FechaCreacion
    {
        get => _fechaCreacion;
        set
        {
            if (value == default)
                throw new ArgumentException("La fecha de creación no es válida.");
            _fechaCreacion = value;
        }
    }

    public bool EsNueva => _id == 0;

    public abstract string Describir();

    public abstract IReadOnlyList<string> Validar();

    public bool EsValido => Validar().Count == 0;

    public override string ToString() => Describir();
}
