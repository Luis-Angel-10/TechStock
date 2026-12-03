using System.Collections.ObjectModel;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;

namespace TechStock.ViewModels;

public class CategoriasViewModel : BaseViewModel
{
    private readonly CategoriaApiService _categorias;

    private Categoria? _categoriaEnEdicion;
    private string _nombre = string.Empty;
    private string _descripcion = string.Empty;
    private string _mensajeValidacion = string.Empty;

    public CategoriasViewModel(CategoriaApiService categorias, DialogoService dialogos) : base(dialogos)
    {
        _categorias = categorias;
        Titulo = "Categorías";

        CargarCommand = new Command(async () => await CargarAsync());
        GuardarCommand = new Command(async () => await GuardarAsync());
        EditarCommand = new Command<Categoria>(IniciarEdicion);
        CancelarEdicionCommand = new Command(LimpiarFormulario);
        EliminarCommand = new Command<Categoria>(async c => await EliminarAsync(c));
    }

    public ObservableCollection<Categoria> Categorias { get; } = [];

    public string Nombre { get => _nombre; set => EstablecerPropiedad(ref _nombre, value); }
    public string Descripcion { get => _descripcion; set => EstablecerPropiedad(ref _descripcion, value); }

    public bool EnEdicion => _categoriaEnEdicion is not null;
    public string TituloFormulario => EnEdicion ? $"Editando: {_categoriaEnEdicion!.Nombre}" : "Nueva categoría";
    public string TextoBotonGuardar => EnEdicion ? "Guardar cambios" : "Agregar categoría";

    public string MensajeValidacion
    {
        get => _mensajeValidacion;
        set
        {
            if (EstablecerPropiedad(ref _mensajeValidacion, value))
                OnPropertyChanged(nameof(TieneErrores));
        }
    }

    public bool TieneErrores => !string.IsNullOrEmpty(MensajeValidacion);

    public Command CargarCommand { get; }
    public Command GuardarCommand { get; }
    public Command<Categoria> EditarCommand { get; }
    public Command CancelarEdicionCommand { get; }
    public Command<Categoria> EliminarCommand { get; }

    public Task CargarAsync() => EjecutarAsync(async () =>
        Categorias.ReemplazarCon(await _categorias.ObtenerTodosAsync()));

    private async Task GuardarAsync()
    {
        var errores = new List<string>();
        var categoria = new Categoria();
        if (_categoriaEnEdicion is not null)
            categoria.Id = _categoriaEnEdicion.Id;

        ValidadorHelper.IntentarAsignar(() => categoria.Nombre = Nombre, errores);
        ValidadorHelper.IntentarAsignar(() => categoria.Descripcion = Descripcion, errores);

        if (errores.Count == 0)
            errores.AddRange(ValidadorHelper.ObtenerErrores(categoria));

        if (errores.Count > 0)
        {
            MensajeValidacion = ValidadorHelper.Unir(errores);
            return;
        }

        MensajeValidacion = string.Empty;
        var eraEdicion = EnEdicion;

        var correcto = await EjecutarAsync(() => _categorias.GuardarAsync(categoria));
        if (!correcto)
            return;

        LimpiarFormulario();
        await CargarAsync();
        await Dialogos.MostrarMensajeAsync(
            eraEdicion ? "Categoría actualizada" : "Categoría registrada",
            $"\"{categoria.Nombre}\" se guardó correctamente.");
    }

    private void IniciarEdicion(Categoria? categoria)
    {
        if (categoria is null)
            return;

        _categoriaEnEdicion = categoria;
        Nombre = categoria.Nombre;
        Descripcion = categoria.Descripcion;
        MensajeValidacion = string.Empty;
        NotificarModo();
    }

    private void LimpiarFormulario()
    {
        _categoriaEnEdicion = null;
        Nombre = string.Empty;
        Descripcion = string.Empty;
        MensajeValidacion = string.Empty;
        NotificarModo();
    }

    private void NotificarModo()
    {
        OnPropertyChanged(nameof(EnEdicion));
        OnPropertyChanged(nameof(TituloFormulario));
        OnPropertyChanged(nameof(TextoBotonGuardar));
    }

    private async Task EliminarAsync(Categoria? categoria)
    {
        if (categoria is null)
            return;

        if (categoria.TieneProductos)
        {
            await Dialogos.MostrarErrorAsync(
                $"\"{categoria.Nombre}\" tiene {categoria.CantidadProductos} producto(s) asociado(s). " +
                "Elimine o cambie de categoría esos productos antes de eliminarla.");
            return;
        }

        var confirmar = await Dialogos.ConfirmarAsync("Eliminar categoría",
            $"¿Desea eliminar la categoría \"{categoria.Nombre}\"?", "Eliminar", "Cancelar");
        if (!confirmar)
            return;

        var correcto = await EjecutarAsync(async () =>
        {
            await _categorias.EliminarAsync(categoria.Id);
            Categorias.Remove(categoria);
        });

        if (correcto)
        {
            if (_categoriaEnEdicion?.Id == categoria.Id)
                LimpiarFormulario();
            await Dialogos.MostrarMensajeAsync("Categoría eliminada", $"\"{categoria.Nombre}\" se eliminó correctamente.");
        }
    }
}
