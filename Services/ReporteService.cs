using TechStock.API.Data;
using TechStock.Models;

namespace TechStock.API.Services;

public class ReporteService(ReporteRepositorio reportes, MovimientoRepositorio movimientos, BaseDatos baseDatos,
    IHostEnvironment entorno)
{
    public Task<List<ProductoCategoriaReporte>> ProductosConCategoriaAsync() =>
        reportes.ObtenerProductosConCategoriaAsync();

    public Task<List<ResumenCategoriaReporte>> ResumenPorCategoriaAsync() =>
        reportes.ObtenerResumenPorCategoriaAsync();

    public async Task<List<MovimientoDto>> MovimientosAsync() =>
        (await movimientos.ObtenerTodosAsync()).Select(m => m.ADto()).ToList();

    public async Task<EstadoApiDto> ObtenerEstadoAsync()
    {
        var (version, nombreBase) = await baseDatos.ObtenerEstadoServidorAsync();
        return new EstadoApiDto
        {
            Estado = "En línea",
            VersionMySql = version,
            BaseDatos = nombreBase,
            Entorno = entorno.EnvironmentName
        };
    }
}
