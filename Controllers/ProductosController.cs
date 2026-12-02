using Microsoft.AspNetCore.Mvc;
using TechStock.API.Services;
using TechStock.Models;

namespace TechStock.API.Controllers;

[ApiController]
[Route("api/productos")]
[Produces("application/json")]
public class ProductosController(ProductoService servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductoDto>>> ObtenerTodos([FromQuery] string? buscar) =>
        await servicio.ObtenerTodosAsync(buscar);

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> ObtenerPorId(int id) =>
        await servicio.ObtenerPorIdAsync(id);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductoDto>> Crear([FromBody] ProductoDto producto)
    {
        var creado = await servicio.CrearAsync(producto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> Actualizar(int id, [FromBody] ProductoDto producto) =>
        await servicio.ActualizarAsync(id, producto);

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await servicio.EliminarAsync(id);
        return NoContent();
    }
}
