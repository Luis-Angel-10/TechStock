using System.Collections.ObjectModel;
using TechStock.API.Data;
using TechStock.Helpers;
using TechStock.Models;
using TechStock.Services;
using TechStock.Services.Pdf;

namespace TechStock.ViewModels;

public class ReportesViewModel : BaseViewModel
{
    private const string OpcionGuardar = "Guardar en Descargas";
    private const string OpcionCompartir = "Compartir";

    private readonly ReporteApiService _reportes;
    private readonly ReportePdfService _generadorPdf;
    private readonly ArchivoPdfService _archivosPdf;

    private int _reporteActivo = 1;
    private string _resumenReporte = string.Empty;

    public ReportesViewModel(ReporteApiService reportes, ReportePdfService generadorPdf,
        ArchivoPdfService archivosPdf, DialogoService dialogos)
        : base(dialogos)
    {
        _reportes = reportes;
        _generadorPdf = generadorPdf;
        _archivosPdf = archivosPdf;
        Titulo = "Reportes";

        CargarCommand = new Command(async () => await CargarAsync());
        SeleccionarReporteCommand = new Command<string>(numero => SeleccionarReporte(int.Parse(numero)));
        ExportarPdfCommand = new Command(async () => await ExportarPdfAsync());
    }

    public ObservableCollection<ProductoCategoriaReporte> ProductosConCategoria { get; } = [];
    public ObservableCollection<ResumenCategoriaReporte> ResumenPorCategoria { get; } = [];
    public ObservableCollection<MovimientoInventario> MovimientosDetallados { get; } = [];

    public bool MostrarReporte1 => _reporteActivo == 1;
    public bool MostrarReporte2 => _reporteActivo == 2;
    public bool MostrarReporte3 => _reporteActivo == 3;

    public string DescripcionReporte => _reporteActivo switch
    {
        1 => "Reporte 1 · INNER JOIN productos ⟶ categorias: cada producto con el nombre de su categoría.",
        2 => "Reporte 2 · LEFT JOIN + GROUP BY: inventario agrupado por categoría (incluye categorías vacías).",
        _ => "Reporte 3 · JOIN de tres tablas: movimientos con su producto y categoría."
    };

    public string SqlReporte => _reporteActivo switch
    {
        1 => $"-- GET /{ReporteApiService.RutaProductosConCategoria}\n{ConsultasJoin.ProductosConCategoria}",
        2 => $"-- GET /{ReporteApiService.RutaResumenPorCategoria}\n{ConsultasJoin.ResumenPorCategoria}",
        _ => $"-- GET /{ReporteApiService.RutaMovimientos}\n{ConsultasJoin.MovimientosDetallados}\nORDER BY {ConsultasJoin.OrdenMovimientos}"
    };

    public string ResumenReporte { get => _resumenReporte; set => EstablecerPropiedad(ref _resumenReporte, value); }

    public Command CargarCommand { get; }
    public Command<string> SeleccionarReporteCommand { get; }
    public Command ExportarPdfCommand { get; }

    public Task CargarAsync() => EjecutarAsync(async () =>
    {
        var tareaProductos = _reportes.ObtenerProductosConCategoriaAsync();
        var tareaResumen = _reportes.ObtenerResumenPorCategoriaAsync();
        var tareaMovimientos = _reportes.ObtenerMovimientosAsync();
        await Task.WhenAll(tareaProductos, tareaResumen, tareaMovimientos);

        ProductosConCategoria.ReemplazarCon(tareaProductos.Result);
        ResumenPorCategoria.ReemplazarCon(tareaResumen.Result);
        MovimientosDetallados.ReemplazarCon(tareaMovimientos.Result);
        ActualizarResumen();
    });

    private async Task ExportarPdfAsync()
    {
        ArchivoPdf? pdf = null;

        var generado = await EjecutarAsync(async () =>
        {
            switch (_reporteActivo)
            {
                case 1:
                    var productos = await _reportes.ObtenerProductosConCategoriaAsync();
                    ProductosConCategoria.ReemplazarCon(productos);
                    ValidarHayDatos(productos.Count);
                    pdf = await Task.Run(() => _generadorPdf.GenerarProductosConCategoria(productos));
                    break;
                case 2:
                    var resumen = await _reportes.ObtenerResumenPorCategoriaAsync();
                    ResumenPorCategoria.ReemplazarCon(resumen);
                    ValidarHayDatos(resumen.Count);
                    pdf = await Task.Run(() => _generadorPdf.GenerarResumenPorCategoria(resumen));
                    break;
                default:
                    var movimientos = await _reportes.ObtenerMovimientosAsync();
                    MovimientosDetallados.ReemplazarCon(movimientos);
                    ValidarHayDatos(movimientos.Count);
                    pdf = await Task.Run(() => _generadorPdf.GenerarMovimientos(movimientos));
                    break;
            }
            ActualizarResumen();
        });

        if (!generado || pdf is null)
            return;

        var opcion = await Dialogos.ElegirOpcionAsync("PDF generado", "Cancelar", OpcionGuardar, OpcionCompartir);
        try
        {
            if (opcion == OpcionGuardar)
            {
                var ruta = await _archivosPdf.GuardarAsync(pdf);
                await Dialogos.MostrarMensajeAsync("PDF guardado", $"El reporte se guardó en:\n{ruta}");
            }
            else if (opcion == OpcionCompartir)
            {
                await _archivosPdf.CompartirAsync(pdf);
            }
        }
        catch (Exception ex)
        {
            await Dialogos.MostrarErrorAsync(MensajesError.Traducir(ex));
        }
    }

    private static void ValidarHayDatos(int filas)
    {
        if (filas == 0)
            throw new InvalidOperationException("El reporte seleccionado no tiene datos para exportar.");
    }

    private void SeleccionarReporte(int numero)
    {
        _reporteActivo = numero;
        OnPropertyChanged(nameof(MostrarReporte1));
        OnPropertyChanged(nameof(MostrarReporte2));
        OnPropertyChanged(nameof(MostrarReporte3));
        OnPropertyChanged(nameof(DescripcionReporte));
        OnPropertyChanged(nameof(SqlReporte));
        ActualizarResumen();
    }

    private void ActualizarResumen()
    {
        ResumenReporte = _reporteActivo switch
        {
            1 => $"{ProductosConCategoria.Count} productos · Valor total: {ProductosConCategoria.Sum(r => r.ValorInventario):C}",
            2 => $"{ResumenPorCategoria.Count} categorías · {ResumenPorCategoria.Sum(r => r.TotalProductos)} productos",
            _ => $"{MovimientosDetallados.Count} movimientos registrados"
        };
    }
}
