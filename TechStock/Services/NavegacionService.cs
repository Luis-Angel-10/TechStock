namespace TechStock.Services;

public class NavegacionService
{
    public Task IrAAsync(string ruta, IDictionary<string, object>? parametros = null) =>
        parametros is null
            ? Shell.Current.GoToAsync(ruta)
            : Shell.Current.GoToAsync(ruta, parametros);

    public Task IrASeccionAsync(string ruta) => Shell.Current.GoToAsync($"//{ruta}");

    public Task RegresarAsync() => Shell.Current.GoToAsync("..");
}
