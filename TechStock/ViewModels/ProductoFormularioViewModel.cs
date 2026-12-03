using System.Collections.ObjectModel;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;

namespace TechStock.ViewModels;

public class ProductoFormularioViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ProductoApiService _productos;
    private readonly CategoriaApiService _categorias;
    private readonly NavegacionService _navegacion;

    private int _productoId;
    private int _existenciasActuales;
    private bool _inicializado;

    private string? _tipoSeleccionado;
    private Categoria? _categoriaSeleccionada;
    private string _nombre = string.Empty;
    private string _descripcion = string.Empty;
    private string _precio = string.Empty;
    private string _existencias = "0";
    private string _garantiaMeses = "12";
    private string _compatibilidad = string.Empty;
    private string _especificacionTecnica = string.Empty;
    private string _mensajeValidacion = string.Empty;

    public ProductoFormularioViewModel(ProductoApiService productos, CategoriaApiService categorias,
        NavegacionService navegacion, DialogoService dialogos) : base(dialogos)
    {
        _productos = productos;
        _categorias = categorias;
        _navegacion = navegacion;
        Titulo = "Nuevo producto";

        GuardarCommand = new Command(async () => await GuardarAsync());
        CancelarCommand = new Command(async () => await _navegacion.RegresarAsync());
    }

    public ObservableCollection<Categoria> Categorias { get; } = [];

    public IReadOnlyList<string> NombresTipos { get; } = ProductoFactory.Tipos.Select(t => t.Nombre).ToList();

    public bool EsEdicion => _productoId > 0;
    public bool ExistenciasEditables => !EsEdicion;
    public string TextoBotonGuardar => EsEdicion ? "Guardar cambios" : "Registrar producto";

    public string? TipoSeleccionado
    {
        get => _tipoSeleccionado;
        set
        {
            if (EstablecerPropiedad(ref _tipoSeleccionado, value))
            {
                OnPropertyChanged(nameof(EsElectronico));
                OnPropertyChanged(nameof(EsAccesorio));
                OnPropertyChanged(nameof(EsComponente));
            }
        }
    }

    public bool EsElectronico => TipoSeleccionado == "Electrónico";
    public bool EsAccesorio => TipoSeleccionado == "Accesorio";
    public bool EsComponente => TipoSeleccionado == "Componente";

    public Categoria? CategoriaSeleccionada { get => _categoriaSeleccionada; set => EstablecerPropiedad(ref _categoriaSeleccionada, value); }
    public string Nombre { get => _nombre; set => EstablecerPropiedad(ref _nombre, value); }
    public string Descripcion { get => _descripcion; set => EstablecerPropiedad(ref _descripcion, value); }
    public string Precio { get => _precio; set => EstablecerPropiedad(ref _precio, value); }
    public string Existencias { get => _existencias; set => EstablecerPropiedad(ref _existencias, value); }
    public string GarantiaMeses { get => _garantiaMeses; set => EstablecerPropiedad(ref _garantiaMeses, value); }
    public string Compatibilidad { get => _compatibilidad; set => EstablecerPropiedad(ref _compatibilidad, value); }
    public string EspecificacionTecnica { get => _especificacionTecnica; set => EstablecerPropiedad(ref _especificacionTecnica, value); }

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

    public Command GuardarCommand { get; }
    public Command CancelarCommand { get; }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue(Rutas.ParametroId, out var valor))
            return;

        _productoId = Convert.ToInt32(valor);
        NotificarModo();
        if (_inicializado)
            _ = EjecutarAsync(CargarProductoAsync);
    }

    public async Task InicializarAsync()
    {
        if (_inicializado)
            return;

        await EjecutarAsync(async () =>
        {
            Categorias.ReemplazarCon(await _categorias.ObtenerTodosAsync());
            _inicializado = true;

            if (EsEdicion)
                await CargarProductoAsync();
            else
                TipoSeleccionado ??= NombresTipos[0];
        });
    }

    private async Task CargarProductoAsync()
    {
        var producto = await _productos.ObtenerPorIdAsync(_productoId)
            ?? throw new InvalidOperationException("El producto ya no existe. Es posible que haya sido eliminado.");

        TipoSeleccionado = producto.TipoDescripcion;
        CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == producto.CategoriaId);
        Nombre = producto.Nombre;
        Descripcion = producto.Descripcion;
        Precio = producto.Precio.ToString("0.00");
        _existenciasActuales = producto.Existencias;
        Existencias = producto.Existencias.ToString();

        switch (producto)
        {
            case ProductoElectronico electronico:
                GarantiaMeses = electronico.GarantiaMeses.ToString();
                break;
            case Accesorio accesorio:
                Compatibilidad = accesorio.Compatibilidad;
                break;
            case Componente componente:
                EspecificacionTecnica = componente.EspecificacionTecnica;
                break;
        }
    }

    private void NotificarModo()
    {
        Titulo = EsEdicion ? "Editar producto" : "Nuevo producto";
        OnPropertyChanged(nameof(EsEdicion));
        OnPropertyChanged(nameof(ExistenciasEditables));
        OnPropertyChanged(nameof(TextoBotonGuardar));
    }

    private ElementoInventario? ConstruirProducto(List<string> errores)
    {
        if (string.IsNullOrEmpty(TipoSeleccionado))
        {
            errores.Add("Seleccione el tipo de producto.");
            return null;
        }

        var producto = ProductoFactory.Crear(ProductoFactory.CodigoDesdeNombre(TipoSeleccionado));
        if (EsEdicion)
            producto.Id = _productoId;

        ValidadorHelper.IntentarAsignar(() => producto.Nombre = Nombre, errores);
        ValidadorHelper.IntentarAsignar(() => producto.Descripcion = Descripcion, errores);

        if (ConversorTexto.IntentarDecimal(Precio, out var precio))
            ValidadorHelper.IntentarAsignar(() => producto.Precio = precio, errores);
        else
            errores.Add("Escriba un precio numérico válido (por ejemplo 1299.50).");

        if (EsEdicion)
            producto.Existencias = _existenciasActuales;
        else if (ConversorTexto.IntentarEntero(Existencias, out var existencias))
            ValidadorHelper.IntentarAsignar(() => producto.Existencias = existencias, errores);
        else
            errores.Add("Las existencias deben ser un número entero.");

        if (CategoriaSeleccionada is null)
            errores.Add("Seleccione una categoría.");
        else
            ValidadorHelper.IntentarAsignar(() => producto.CategoriaId = CategoriaSeleccionada.Id, errores);

        switch (producto)
        {
            case ProductoElectronico electronico:
                if (ConversorTexto.IntentarEntero(GarantiaMeses, out var garantia))
                    ValidadorHelper.IntentarAsignar(() => electronico.GarantiaMeses = garantia, errores);
                else
                    errores.Add("La garantía debe ser un número entero de meses.");
                break;
            case Accesorio accesorio:
                ValidadorHelper.IntentarAsignar(() => accesorio.Compatibilidad = Compatibilidad, errores);
                break;
            case Componente componente:
                ValidadorHelper.IntentarAsignar(() => componente.EspecificacionTecnica = EspecificacionTecnica, errores);
                break;
        }

        if (errores.Count == 0)
            errores.AddRange(ValidadorHelper.ObtenerErrores(producto));

        return producto;
    }

    private async Task GuardarAsync()
    {
        var errores = new List<string>();
        var producto = ConstruirProducto(errores);

        if (producto is null || errores.Count > 0)
        {
            MensajeValidacion = ValidadorHelper.Unir(errores);
            return;
        }

        MensajeValidacion = string.Empty;
        var eraEdicion = EsEdicion;

        var correcto = await EjecutarAsync(() => _productos.GuardarAsync(producto));
        if (!correcto)
            return;

        await Dialogos.MostrarMensajeAsync(
            eraEdicion ? "Producto actualizado" : "Producto registrado",
            $"\"{producto.Nombre}\" se {(eraEdicion ? "actualizó" : "registró")} correctamente.");
        await _navegacion.RegresarAsync();
    }
}
