namespace TechStock.Interfaces;

public interface IInventariable
{
    int Existencias { get; }

    int StockMinimo { get; }

    bool RequiereReabastecimiento { get; }

    void RegistrarEntrada(int cantidad);

    void RegistrarSalida(int cantidad);

    decimal CalcularValorInventario();
}
