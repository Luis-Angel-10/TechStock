namespace TechStock.Services;

public class DialogoService
{
    private static Page PaginaActual =>
        Shell.Current?.CurrentPage
        ?? Application.Current?.Windows.FirstOrDefault()?.Page
        ?? throw new InvalidOperationException("No hay una página activa para mostrar el mensaje.");

    public Task MostrarMensajeAsync(string titulo, string mensaje) =>
        MainThread.InvokeOnMainThreadAsync(() => PaginaActual.DisplayAlertAsync(titulo, mensaje, "Aceptar"));

    public Task MostrarErrorAsync(string mensaje) => MostrarMensajeAsync("Atención", mensaje);

    public Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar = "Sí", string cancelar = "No") =>
        MainThread.InvokeOnMainThreadAsync(() => PaginaActual.DisplayAlertAsync(titulo, mensaje, aceptar, cancelar));

    public Task<string?> ElegirOpcionAsync(string titulo, string cancelar, params string[] opciones) =>
        MainThread.InvokeOnMainThreadAsync<string?>(async () =>
            await PaginaActual.DisplayActionSheetAsync(titulo, cancelar, null, opciones));
}
