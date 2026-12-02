using Microsoft.AspNetCore.Mvc;
using TechStock.API.Services;
using TechStock.Models;

namespace TechStock.API.Controllers;

[ApiController]
[Route("api/estado")]
[Produces("application/json")]
public class EstadoController(ReporteService servicio) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<EstadoApiDto>> Obtener() =>
        await servicio.ObtenerEstadoAsync();
}
