using TechStock.Interfaces;

namespace TechStock.Helpers;

public static class ValidadorHelper
{
    public static IReadOnlyList<string> ObtenerErrores<T>(T entidad) where T : IValidable
    {
        if (entidad is null)
            return ["No hay datos para validar."];
        return entidad.Validar();
    }

    public static void AsegurarValido<T>(T entidad) where T : IValidable
    {
        var errores = ObtenerErrores(entidad);
        if (errores.Count > 0)
            throw new ArgumentException(Unir(errores));
    }

    public static void IntentarAsignar(Action asignacion, List<string> errores)
    {
        try
        {
            asignacion();
        }
        catch (ArgumentException ex)
        {
            errores.Add(ex.Message);
        }
    }

    public static string Unir(IEnumerable<string> errores) =>
        string.Join(Environment.NewLine, errores.Distinct().Select(e => $"• {e}"));
}
