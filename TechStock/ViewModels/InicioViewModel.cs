using System.Collections.ObjectModel;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;

namespace TechStock.ViewModels;

public class InicioViewModel : BaseViewModel
{
    private readonly ProductoApiService _productos;
    private readonly CategoriaApiService _categorias;
    private readonly ApiCliente _api;
    private readonly NavegacionService _navegacion;

    private int _totalProductos;
    private int _totalCategorias;
    private int _totalExistencias;
    private decimal _valorInventario;
    private string _estadoConexion = "Cargando información...";
    private bool _conectado;

    public InicioViewModel(ProductoApiService productos, CategoriaApiService categorias, ApiCliente api,
        NavegacionService navegacion, DialogoService dialogos) : base(dialogos)
    {
        _productos = productos;
        _categorias = categorias;
        _api = api;
        _navegacion = navegacion;
        Titulo = "Inicio";

        CargarCommand = new Command(async () => await CargarAsync());
        IrACommand = new Command<string>(async ruta => await _navegacion.IrASeccionAsync(ruta));
        NuevoProductoCommand = new Command(async () => await _navegacion.IrAAsync(Rutas.ProductoFormulario));
    }

    public ObservableCollection<ElementoInventario> ProductosBajoStock { get; } = [];

    public int TotalProductos { get => _totalProductos; set => EstablecerPropiedad(ref _totalProductos, value); }
    public int TotalCategorias { get => _totalCategorias; set => EstablecerPropiedad(ref _totalCategorias, value); }
    public int TotalExistencias { get => _totalExistencias; set => EstablecerPropiedad(ref _totalExistencias, value); }
    public decimal ValorInventario { get => _valorInventario; set => EstablecerPropiedad(ref _valorInventario, value); }
    public string EstadoConexion { get => _estadoConexion; set => EstablecerPropiedad(ref _estadoConexion, value); }
    public bool Conectado { get => _conectado; set => EstablecerPropiedad(ref _conectado, value); }

    public Command CargarCommand { get; }
    public Command<string> IrACommand { get; }
    public Command NuevoProductoCommand { get; }

    public async Task CargarAsync()
    {
        var correcto = await EjecutarAsync(async () =>
        {
            try
            {
                await _api.ObtenerEstadoAsync();
            }
            catch (ApiException ex)
            {
                EstadoConexion = ex.SinConexion
                    ? "Sin conexión. No se pudo cargar la información."
                    : "El servicio no está disponible en este momento.";
                throw;
            }
            var tareaProductos = _productos.ObtenerTodosAsync();
            var tareaCategorias = _categorias.ContarAsync();
            await Task.WhenAll(tareaProductos, tareaCategorias);

            var productos = tareaProductos.Result;
            TotalCategorias = tareaCategorias.Result;

            TotalProductos = productos.Count;
            TotalExistencias = productos.Sum(p => p.Existencias);

            ValorInventario = productos.Sum(p => p.CalcularValorInventario());

            ProductosBajoStock.ReemplazarCon(productos
                .Where(p => p.RequiereReabastecimiento)
                .OrderBy(p => p.Existencias));

            EstadoConexion = "Información actualizada";
            Conectado = true;
        });

        if (!correcto)
        {
            Conectado = false;
            if (EstadoConexion is "Información actualizada" or "Cargando información...")
                EstadoConexion = "No se pudo cargar la información.";
        }
    }
}
