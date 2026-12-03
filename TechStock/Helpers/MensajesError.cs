using System.Text.Json;
using TechStock.Services;

namespace TechStock.Helpers;

public static class MensajesError
{
    public static string Traducir(Exception ex)
    {
        System.Diagnostics.Debug.WriteLine(ex);

        return ex switch
        {
            ApiException api => api.Message,
            ArgumentException or InvalidOperationException => ex.Message,
            HttpRequestException =>
                "No se pudo cargar la información. Verifique su conexión a internet e intente de nuevo.",
            TimeoutException => "La operación está tardando más de lo esperado. Intente de nuevo.",
            OperationCanceledException => "La operación fue cancelada.",
            JsonException or NotSupportedException => "No se pudo procesar la información recibida. Intente de nuevo.",
            _ => "Ocurrió un error inesperado. Intente de nuevo."
        };
    }
}
