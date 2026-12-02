using Microsoft.AspNetCore.Mvc;
using TechStock.API.Services;
using TechStock.Models;

namespace TechStock.API.Controllers;

[ApiController]
[Route("api/movimientos")]
[Produces("application/json")]
public class MovimientosController(MovimientoService servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MovimientoDto>>> Obtener([FromQuery] int? productoId) =>
        await servicio.ObtenerAsync(productoId);

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovimientoDto>> ObtenerPorId(int id) =>
        await servicio.ObtenerPorIdAsync(id);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MovimientoDto>> Registrar([FromBody] MovimientoDto movimiento)
    {
        var registrado = await servicio.RegistrarAsync(movimiento);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = registrado.Id }, registrado);
    }
}
