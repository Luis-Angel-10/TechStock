using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using TechStock.Helpers;
using TechStock.Models;

namespace TechStock.Services;

public class ApiCliente
{
    private readonly SemaphoreSlim _candado = new(1, 1);
    private HttpClient? _http;

    public string UrlBase => _http?.BaseAddress?.ToString() ?? "(sin configurar)";

    public Task<EstadoApiDto> ObtenerEstadoAsync() =>
        GetAsync("api/estado", ApiJsonContext.Default.EstadoApiDto);

    public async Task<T> GetAsync<T>(string ruta, JsonTypeInfo<T> tipo)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Get, ruta, null);
        return await LeerAsync(respuesta, tipo);
    }

    public async Task<T?> GetONuloAsync<T>(string ruta, JsonTypeInfo<T> tipo) where T : class
    {
        using var respuesta = await EnviarAsync(HttpMethod.Get, ruta, null, permitir404: true);
        return respuesta.StatusCode == HttpStatusCode.NotFound ? null : await LeerAsync(respuesta, tipo);
    }

    public async Task<TRespuesta> PostAsync<TCuerpo, TRespuesta>(string ruta, TCuerpo cuerpo,
        JsonTypeInfo<TCuerpo> tipoCuerpo, JsonTypeInfo<TRespuesta> tipoRespuesta)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Post, ruta, JsonContent.Create(cuerpo, tipoCuerpo));
        return await LeerAsync(respuesta, tipoRespuesta);
    }

    public async Task<TRespuesta> PutAsync<TCuerpo, TRespuesta>(string ruta, TCuerpo cuerpo,
        JsonTypeInfo<TCuerpo> tipoCuerpo, JsonTypeInfo<TRespuesta> tipoRespuesta)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Put, ruta, JsonContent.Create(cuerpo, tipoCuerpo));
        return await LeerAsync(respuesta, tipoRespuesta);
    }

    public async Task<bool> DeleteAsync(string ruta)
    {
        using var respuesta = await EnviarAsync(HttpMethod.Delete, ruta, null, permitir404: true);
        return respuesta.StatusCode != HttpStatusCode.NotFound;
    }

    private async Task<HttpResponseMessage> EnviarAsync(HttpMethod metodo, string ruta, HttpContent? contenido,
        bool permitir404 = false)
    {
        var http = await ObtenerClienteAsync().ConfigureAwait(false);
        using var solicitud = new HttpRequestMessage(metodo, ruta) { Content = contenido };

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await http.SendAsync(solicitud).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new ApiException(
                "No se pudo cargar la información. Verifique su conexión a internet e intente de nuevo.",
                interna: ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new ApiException(
                "La operación está tardando más de lo esperado. Intente de nuevo en unos momentos.",
                interna: ex);
        }

        if (respuesta.IsSuccessStatusCode || (permitir404 && respuesta.StatusCode == HttpStatusCode.NotFound))
            return respuesta;

        using (respuesta)
            throw await CrearExcepcionAsync(respuesta).ConfigureAwait(false);
    }

    private static async Task<T> LeerAsync<T>(HttpResponseMessage respuesta, JsonTypeInfo<T> tipo)
    {
        try
        {
            return await respuesta.Content.ReadFromJsonAsync(tipo).ConfigureAwait(false)
                ?? throw new ApiException(MensajeRespuestaInvalida, respuesta.StatusCode);
        }
        catch (JsonException ex)
        {
            throw new ApiException(MensajeRespuestaInvalida, respuesta.StatusCode, ex);
        }
    }

    private const string MensajeRespuestaInvalida = "No se pudo procesar la información recibida. Intente de nuevo.";

    private static readonly string[] TerminosTecnicos =
        ["mysql", "base de datos", "api", "servidor", "sql", "json", "check", "script", "railway"];

    private static async Task<ApiException> CrearExcepcionAsync(HttpResponseMessage respuesta)
    {
        string? detalle = null;
        try
        {
            var problema = await respuesta.Content.ReadFromJsonAsync(ApiJsonContext.Default.ProblemaApi).ConfigureAwait(false);
            detalle = problema?.Detail ?? problema?.Title;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or InvalidOperationException)
        {
        }

        var codigo = (int)respuesta.StatusCode;
        var original = new Exception($"HTTP {codigo} {respuesta.ReasonPhrase}: {detalle}");

        var mensaje = codigo < 500 && EsMensajeParaUsuario(detalle)
            ? detalle!
            : respuesta.StatusCode switch
            {
                HttpStatusCode.NotFound => "La información solicitada no existe o fue eliminada.",
                HttpStatusCode.BadRequest => "Los datos enviados no son válidos. Revíselos e intente de nuevo.",
                HttpStatusCode.Conflict => "No se pudo completar la operación. Es posible que el registro haya sido modificado o eliminado.",
                HttpStatusCode.ServiceUnavailable => "El servicio no está disponible en este momento. Intente más tarde.",
                _ => "No se pudo completar la operación. Intente de nuevo más tarde."
            };
        return new ApiException(mensaje, respuesta.StatusCode, original);
    }

    private static bool EsMensajeParaUsuario(string? detalle) =>
        !string.IsNullOrWhiteSpace(detalle) &&
        !TerminosTecnicos.Any(t => System.Text.RegularExpressions.Regex.IsMatch(
            detalle, $@"\b{t}\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase));

    private async Task<HttpClient> ObtenerClienteAsync()
    {
        if (_http is not null)
            return _http;

        await _candado.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_http is null)
            {
                var configuracion = await ConfiguracionApi.CargarAsync().ConfigureAwait(false);
                _http = new HttpClient
                {
                    BaseAddress = configuracion.ObtenerUrlBase(),
                    Timeout = TimeSpan.FromSeconds(Math.Clamp(configuracion.TiempoEsperaSegundos, 3, 120))
                };
                _http.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            }
            return _http;
        }
        finally
        {
            _candado.Release();
        }
    }
}
