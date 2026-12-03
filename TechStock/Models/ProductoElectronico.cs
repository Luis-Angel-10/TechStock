namespace TechStock.Models;

public class ProductoElectronico : ElementoInventario
{
    public const string Codigo = "ELECTRONICO";
    public const int GarantiaMaximaMeses = 60;

    private int _garantiaMeses;

    public int GarantiaMeses
    {
        get => _garantiaMeses;
        set
        {
            if (value < 0 || value > GarantiaMaximaMeses)
                throw new ArgumentException($"La garantía debe estar entre 0 y {GarantiaMaximaMeses} meses.");
            _garantiaMeses = value;
        }
    }

    public override string CodigoTipo => Codigo;
    public override string TipoDescripcion => "Electrónico";

    public override int StockMinimo => 5;

    public override int TiempoRevisionMs => 1200;

    public override string ObtenerDetalleEspecifico() =>
        GarantiaMeses == 0 ? "Sin garantía" : $"Garantía: {GarantiaMeses} meses";

    public override string EvaluarStock()
    {
        var estado = base.EvaluarStock();
        return RequiereReabastecimiento ? $"{estado} · Pedido especial al proveedor" : estado;
    }

    protected override void ValidarDatosEspecificos(List<string> errores)
    {
        if (GarantiaMeses is < 0 or > GarantiaMaximaMeses)
            errores.Add($"La garantía debe estar entre 0 y {GarantiaMaximaMeses} meses.");
    }
}
