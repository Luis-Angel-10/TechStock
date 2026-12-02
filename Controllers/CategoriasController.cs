using Microsoft.AspNetCore.Mvc;
using TechStock.API.Services;
using TechStock.Models;

namespace TechStock.API.Controllers;

[ApiController]
[Route("api/categorias")]
[Produces("application/json")]
public class CategoriasController(CategoriaService servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoriaDto>>> ObtenerTodas() =>
        await servicio.ObtenerTodasAsync();

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> ObtenerPorId(int id) =>
        await servicio.ObtenerPorIdAsync(id);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> Crear([FromBody] CategoriaDto categoria)
    {
        var creada = await servicio.CrearAsync(categoria);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> Actualizar(int id, [FromBody] CategoriaDto categoria) =>
        await servicio.ActualizarAsync(id, categoria);

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await servicio.EliminarAsync(id);
        return NoContent();
    }
}
