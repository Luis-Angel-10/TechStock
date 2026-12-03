namespace TechStock.Models;

public class Accesorio : ElementoInventario
{
    public const string Codigo = "ACCESORIO";
    public const int LongitudMaximaCompatibilidad = 120;

    private string _compatibilidad = string.Empty;

    public string Compatibilidad
    {
        get => _compatibilidad;
        set
        {
            var texto = value?.Trim() ?? string.Empty;
            if (texto.Length == 0)
                throw new ArgumentException("Indique con qué equipos es compatible el accesorio.");
            if (texto.Length > LongitudMaximaCompatibilidad)
                throw new ArgumentException($"La compatibilidad no puede superar {LongitudMaximaCompatibilidad} caracteres.");
            _compatibilidad = texto;
        }
    }

    public override string CodigoTipo => Codigo;
    public override string TipoDescripcion => "Accesorio";

    public override int StockMinimo => 15;

    public override int TiempoRevisionMs => 500;

    public override string ObtenerDetalleEspecifico() => $"Compatible con: {Compatibilidad}";

    public override string EvaluarStock()
    {
        var estado = base.EvaluarStock();
        return RequiereReabastecimiento ? $"{estado} · Pedir paquete de 10 piezas" : estado;
    }

    protected override void ValidarDatosEspecificos(List<string> errores)
    {
        if (string.IsNullOrWhiteSpace(Compatibilidad))
            errores.Add("Indique con qué equipos es compatible el accesorio.");
    }
}
