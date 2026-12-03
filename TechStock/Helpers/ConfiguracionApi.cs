using System.Text.Json;
using TechStock.Services;

namespace TechStock.Helpers;

public class ConfiguracionApi
{
    public const string NombreArchivo = "apiconfig.json";

    public string UrlWindows { get; set; } = "https://localhost:7240/";
    public string UrlAndroid { get; set; } = "http://10.0.2.2:5282/";
    public int TiempoEsperaSegundos { get; set; } = 15;

    public static async Task<ConfiguracionApi> CargarAsync()
    {
        try
        {
            await using var flujo = await FileSystem.OpenAppPackageFileAsync(NombreArchivo);
            return await JsonSerializer.DeserializeAsync(flujo, ApiJsonContext.Default.ConfiguracionApi)
                ?? new ConfiguracionApi();
        }
        catch (FileNotFoundException)
        {
            return new ConfiguracionApi();
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(MensajeConfiguracionInvalida, ex);
        }
    }

    public Uri ObtenerUrlBase()
    {
        var texto = DeviceInfo.Platform == DevicePlatform.Android ? UrlAndroid : UrlWindows;
        if (!texto.EndsWith('/'))
            texto += "/";

        if (!Uri.TryCreate(texto, UriKind.Absolute, out var url))
            throw new InvalidOperationException(MensajeConfiguracionInvalida,
                new FormatException($"La dirección \"{texto}\" de {NombreArchivo} no es válida."));
        return url;
    }

    private const string MensajeConfiguracionInvalida =
        "La configuración de la aplicación no es válida. Contacte al administrador.";
}
