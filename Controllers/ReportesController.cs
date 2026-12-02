using Microsoft.AspNetCore.Mvc;
using TechStock.API.Services;
using TechStock.Models;

namespace TechStock.API.Controllers;

[ApiController]
[Route("api/reportes")]
[Produces("application/json")]
public class ReportesController(ReporteService servicio) : ControllerBase
{
    [HttpGet("productos-categorias")]
    public async Task<ActionResult<List<ProductoCategoriaReporte>>> ProductosConCategoria() =>
        await servicio.ProductosConCategoriaAsync();

    [HttpGet("resumen-categorias")]
    public async Task<ActionResult<List<ResumenCategoriaReporte>>> ResumenPorCategoria() =>
        await servicio.ResumenPorCategoriaAsync();

    [HttpGet("movimientos")]
    public async Task<ActionResult<List<MovimientoDto>>> Movimientos() =>
        await servicio.MovimientosAsync();
}
