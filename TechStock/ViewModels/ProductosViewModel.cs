using System.Collections.ObjectModel;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;

namespace TechStock.ViewModels;

public class ProductosViewModel : BaseViewModel
{
    private readonly ProductoApiService _productos;
    private readonly NavegacionService _navegacion;

    private string _textoBusqueda = string.Empty;
    private string _resumen = string.Empty;

    public ProductosViewModel(ProductoApiService productos, NavegacionService navegacion, DialogoService dialogos)
        : base(dialogos)
    {
        _productos = productos;
        _navegacion = navegacion;
        Titulo = "Productos";

        CargarCommand = new Command(async () => await CargarAsync());
        BuscarCommand = new Command(async () => await CargarAsync());
        NuevoCommand = new Command(async () => await _navegacion.IrAAsync(Rutas.ProductoFormulario));
        VerDetalleCommand = new Command<ElementoInventario>(async p => await VerDetalleAsync(p));
        EditarCommand = new Command<ElementoInventario>(async p => await EditarAsync(p));
        EliminarCommand = new Command<ElementoInventario>(async p => await EliminarAsync(p));
    }

    public ObservableCollection<ElementoInventario> Productos { get; } = [];

    public string TextoBusqueda
    {
        get => _textoBusqueda;
        set
        {
            var anterior = _textoBusqueda;
            if (EstablecerPropiedad(ref _textoBusqueda, value ?? string.Empty)
                && string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(anterior))
            {
                BuscarCommand.Execute(null);
            }
        }
    }

    public string Resumen { get => _resumen; set => EstablecerPropiedad(ref _resumen, value); }

    public Command CargarCommand { get; }
    public Command BuscarCommand { get; }
    public Command NuevoCommand { get; }
    public Command<ElementoInventario> VerDetalleCommand { get; }
    public Command<ElementoInventario> EditarCommand { get; }
    public Command<ElementoInventario> EliminarCommand { get; }

    public Task CargarAsync() => EjecutarAsync(async () =>
    {
        var lista = await _productos.BuscarAsync(TextoBusqueda);
        Productos.ReemplazarCon(lista);
        Resumen = string.IsNullOrWhiteSpace(TextoBusqueda)
            ? $"{lista.Count} productos registrados"
            : $"{lista.Count} resultado(s) para \"{TextoBusqueda.Trim()}\"";
    });

    private Task VerDetalleAsync(ElementoInventario? producto) =>
        producto is null
            ? Task.CompletedTask
            : _navegacion.IrAAsync(Rutas.ProductoDetalle, new Dictionary<string, object> { [Rutas.ParametroId] = producto.Id });

    private Task EditarAsync(ElementoInventario? producto) =>
        producto is null
            ? Task.CompletedTask
            : _navegacion.IrAAsync(Rutas.ProductoFormulario, new Dictionary<string, object> { [Rutas.ParametroId] = producto.Id });

    private async Task EliminarAsync(ElementoInventario? producto)
    {
        if (producto is null)
            return;

        var confirmar = await Dialogos.ConfirmarAsync("Eliminar producto",
            $"¿Desea eliminar \"{producto.Nombre}\"? También se eliminará su historial de movimientos.",
            "Eliminar", "Cancelar");
        if (!confirmar)
            return;

        var correcto = await EjecutarAsync(async () =>
        {
            if (!await _productos.EliminarAsync(producto.Id))
                throw new InvalidOperationException("El producto ya no existe. Es posible que haya sido eliminado.");
            Productos.Remove(producto);
            Resumen = $"{Productos.Count} productos mostrados";
        });

        if (correcto)
            await Dialogos.MostrarMensajeAsync("Producto eliminado", $"\"{producto.Nombre}\" se eliminó correctamente.");
    }
}
