using TechStock.Models;

namespace TechStock.Services;

public class ReporteApiService(ApiCliente api)
{
    public const string RutaProductosConCategoria = "api/reportes/productos-categorias";
    public const string RutaResumenPorCategoria = "api/reportes/resumen-categorias";
    public const string RutaMovimientos = "api/reportes/movimientos";

    public Task<List<ProductoCategoriaReporte>> ObtenerProductosConCategoriaAsync() =>
        api.GetAsync(RutaProductosConCategoria, ApiJsonContext.Default.ListProductoCategoriaReporte);

    public Task<List<ResumenCategoriaReporte>> ObtenerResumenPorCategoriaAsync() =>
        api.GetAsync(RutaResumenPorCategoria, ApiJsonContext.Default.ListResumenCategoriaReporte);

    public async Task<List<MovimientoInventario>> ObtenerMovimientosAsync() =>
        (await api.GetAsync(RutaMovimientos, ApiJsonContext.Default.ListMovimientoDto))
            .Select(m => m.AModelo())
            .ToList();
}
