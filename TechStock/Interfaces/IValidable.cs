namespace TechStock.Interfaces;

public interface IValidable
{
    IReadOnlyList<string> Validar();

    bool EsValido { get; }
}
