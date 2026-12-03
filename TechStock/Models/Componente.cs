namespace TechStock.Models;

public class Componente : ElementoInventario
{
    public const string Codigo = "COMPONENTE";
    public const int LongitudMaximaEspecificacion = 120;

    private string _especificacionTecnica = string.Empty;

    public string EspecificacionTecnica
    {
        get => _especificacionTecnica;
        set
        {
            var texto = value?.Trim() ?? string.Empty;
            if (texto.Length == 0)
                throw new ArgumentException("La especificación técnica del componente es obligatoria.");
            if (texto.Length > LongitudMaximaEspecificacion)
                throw new ArgumentException($"La especificación no puede superar {LongitudMaximaEspecificacion} caracteres.");
            _especificacionTecnica = texto;
        }
    }

    public override string CodigoTipo => Codigo;
    public override string TipoDescripcion => "Componente";
    public override int StockMinimo => 8;

    public override int TiempoRevisionMs => 900;

    public override string ObtenerDetalleEspecifico() => $"Especificación: {EspecificacionTecnica}";

    public override string EvaluarStock()
    {
        var estado = base.EvaluarStock();
        return RequiereReabastecimiento ? $"{estado} · Verificar compatibilidad antes de pedir" : estado;
    }

    protected override void ValidarDatosEspecificos(List<string> errores)
    {
        if (string.IsNullOrWhiteSpace(EspecificacionTecnica))
            errores.Add("La especificación técnica del componente es obligatoria.");
    }
}
