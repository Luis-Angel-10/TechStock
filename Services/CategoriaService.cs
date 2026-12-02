using TechStock.API.Data;
using TechStock.Models;

namespace TechStock.API.Services;

public class CategoriaService(CategoriaRepositorio categorias)
{
    public async Task<List<CategoriaDto>> ObtenerTodasAsync() =>
        (await categorias.ObtenerTodosAsync()).Select(c => c.ADto()).ToList();

    public async Task<CategoriaDto> ObtenerPorIdAsync(int id)
    {
        var categoria = await categorias.ObtenerPorIdAsync(id)
            ?? throw new RecursoNoEncontradoException($"No existe la categoría con id {id}.");
        return categoria.ADto();
    }

    public async Task<CategoriaDto> CrearAsync(CategoriaDto dto)
    {
        dto.Id = 0;
        dto.CantidadProductos = 0;
        var id = await categorias.GuardarAsync(dto.AModelo());
        return await ObtenerPorIdAsync(id);
    }

    public async Task<CategoriaDto> ActualizarAsync(int id, CategoriaDto dto)
    {
        await ObtenerPorIdAsync(id);
        dto.Id = id;
        dto.CantidadProductos = 0;
        await categorias.GuardarAsync(dto.AModelo());
        return await ObtenerPorIdAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        if (!await categorias.EliminarAsync(id))
            throw new RecursoNoEncontradoException($"No existe la categoría con id {id}.");
    }
}
