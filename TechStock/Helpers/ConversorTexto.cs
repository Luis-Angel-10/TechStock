using System.Globalization;

namespace TechStock.Helpers;

public static class ConversorTexto
{
    public static bool IntentarDecimal(string? texto, out decimal valor)
    {
        texto = texto?.Trim().Replace("$", string.Empty) ?? string.Empty;
        return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor)
            || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
    }

    public static bool IntentarEntero(string? texto, out int valor) =>
        int.TryParse(texto?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out valor);
}
