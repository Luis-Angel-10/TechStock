using TechStock.API.Data;
using TechStock.Models;

namespace TechStock.API.Services;

public class ProductoService(ProductoRepositorio productos)
{
    public async Task<List<ProductoDto>> ObtenerTodosAsync(string? buscar) =>
        (await productos.BuscarAsync(buscar)).Select(p => p.ADto()).ToList();

    public async Task<ProductoDto> ObtenerPorIdAsync(int id) =>
        (await ObtenerModeloAsync(id)).ADto();

    public async Task<ProductoDto> CrearAsync(ProductoDto dto)
    {
        dto.Id = 0;
        var producto = dto.AModelo();
        var id = await productos.GuardarAsync(producto);
        return await ObtenerPorIdAsync(id);
    }

    public async Task<ProductoDto> ActualizarAsync(int id, ProductoDto dto)
    {
        var actual = await ObtenerModeloAsync(id);
        dto.Id = id;
        dto.Existencias = actual.Existencias;
        await productos.GuardarAsync(dto.AModelo());
        return await ObtenerPorIdAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        if (!await productos.EliminarAsync(id))
            throw new RecursoNoEncontradoException($"No existe el producto con id {id}.");
    }

    private async Task<ElementoInventario> ObtenerModeloAsync(int id) =>
        await productos.ObtenerPorIdAsync(id)
        ?? throw new RecursoNoEncontradoException($"No existe el producto con id {id}.");
}
