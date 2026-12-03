using System.Collections.ObjectModel;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;

namespace TechStock.ViewModels;

public class ProcesamientoViewModel : BaseViewModel
{
    private readonly ProductoApiService _productos;
    private readonly ProcesamientoService _procesamiento;

    private CancellationTokenSource? _cancelacion;
    private bool _enEjecucion;
    private int _rondas = 3;
    private double _progreso;
    private string _textoProgreso = "0 %";
    private string _estado = "Listo para iniciar.";
    private int _procesados;
    private int _conAlerta;
    private decimal _valorTotal;
    private string _tiempo = "0.0 s";
    private int _toquesInterfaz;

    public ProcesamientoViewModel(ProductoApiService productos, ProcesamientoService procesamiento,
        DialogoService dialogos) : base(dialogos)
    {
        _productos = productos;
        _procesamiento = procesamiento;
        Titulo = "Procesamiento";
        HiloInterfaz = Environment.CurrentManagedThreadId;

        IniciarCommand = new Command(async () => await IniciarAsync(), () => !EnEjecucion);
        CancelarCommand = new Command(Cancelar, () => EnEjecucion);
        ProbarInterfazCommand = new Command(() => ToquesInterfaz++);
    }

    public ObservableCollection<ResultadoRevision> Resultados { get; } = [];

    public int HiloInterfaz { get; }

    public int HilosSimultaneos => ProcesamientoService.HilosSimultaneos;

    public bool EnEjecucion
    {
        get => _enEjecucion;
        set
        {
            if (!EstablecerPropiedad(ref _enEjecucion, value))
                return;
            OnPropertyChanged(nameof(NoEnEjecucion));
            IniciarCommand.ChangeCanExecute();
            CancelarCommand.ChangeCanExecute();
        }
    }

    public bool NoEnEjecucion => !EnEjecucion;

    public int Rondas
    {
        get => _rondas;
        set => EstablecerPropiedad(ref _rondas, Math.Clamp(value, 1, 5));
    }

    public double Progreso { get => _progreso; set => EstablecerPropiedad(ref _progreso, value); }
    public string TextoProgreso { get => _textoProgreso; set => EstablecerPropiedad(ref _textoProgreso, value); }
    public string Estado { get => _estado; set => EstablecerPropiedad(ref _estado, value); }
    public int Procesados { get => _procesados; set => EstablecerPropiedad(ref _procesados, value); }
    public int ConAlerta { get => _conAlerta; set => EstablecerPropiedad(ref _conAlerta, value); }
    public decimal ValorTotal { get => _valorTotal; set => EstablecerPropiedad(ref _valorTotal, value); }
    public string Tiempo { get => _tiempo; set => EstablecerPropiedad(ref _tiempo, value); }
    public int ToquesInterfaz { get => _toquesInterfaz; set => EstablecerPropiedad(ref _toquesInterfaz, value); }

    public Command IniciarCommand { get; }
    public Command CancelarCommand { get; }
    public Command ProbarInterfazCommand { get; }

    private async Task IniciarAsync()
    {
        if (EnEjecucion)
            return;

        EnEjecucion = true;
        _cancelacion = new CancellationTokenSource();
        Resultados.Clear();
        Progreso = 0;
        TextoProgreso = "0 %";
        Procesados = 0;
        ConAlerta = 0;
        ValorTotal = 0;
        Tiempo = "0.0 s";
        ToquesInterfaz = 0;

        try
        {
            Estado = "Cargando productos...";
            var productos = await _productos.ObtenerTodosAsync();
            if (productos.Count == 0)
            {
                Estado = "No hay productos registrados para procesar.";
                return;
            }

            var trabajos = Enumerable.Range(1, Rondas)
                .SelectMany(ronda => productos.Select(p => (Producto: p, Ronda: ronda)))
                .ToList();

            Estado = $"Revisando {trabajos.Count} productos con {HilosSimultaneos} hilos en segundo plano...";

            var progreso = new Progress<ProgresoProcesamiento>(p =>
            {
                Progreso = p.Fraccion;
                TextoProgreso = $"{p.Fraccion:P0} · {p.Procesados} de {p.Total}";
                Procesados = p.Procesados;
                ConAlerta = p.ConAlerta;
                ValorTotal = p.ValorAcumulado;
                Tiempo = $"{p.Transcurrido.TotalSeconds:0.0} s";
            });

            var resumen = await _procesamiento.RevisarInventarioAsync(
                trabajos, progreso, AgregarResultadoDesdeOtroHilo, _cancelacion.Token);

            Procesados = resumen.Procesados;
            ConAlerta = resumen.ConAlerta;
            ValorTotal = resumen.ValorTotal;
            Tiempo = $"{resumen.Duracion.TotalSeconds:0.0} s";

            Estado = resumen.Cancelado
                ? $"Operación CANCELADA por el usuario. Se revisaron {resumen.Procesados} de {resumen.Total} productos."
                : $"Revisión completada: {resumen.Procesados} productos en {resumen.Duracion.TotalSeconds:0.0} s.";
        }
        catch (Exception ex)
        {
            Estado = "La operación terminó con un error.";
            await Dialogos.MostrarErrorAsync(MensajesError.Traducir(ex));
        }
        finally
        {
            _cancelacion?.Dispose();
            _cancelacion = null;
            EnEjecucion = false;
        }
    }

    private void AgregarResultadoDesdeOtroHilo(ResultadoRevision resultado)
    {
        MainThread.BeginInvokeOnMainThread(() => Resultados.Insert(0, resultado));
    }

    private void Cancelar()
    {
        if (_cancelacion is null || _cancelacion.IsCancellationRequested)
            return;

        _cancelacion.Cancel();
        Estado = "Cancelando... esperando a que terminen los hilos activos.";
    }
}
