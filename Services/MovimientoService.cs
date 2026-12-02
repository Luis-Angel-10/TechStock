using TechStock.API.Data;
using TechStock.Models;

namespace TechStock.API.Services;

public class MovimientoService(MovimientoRepositorio movimientos, ProductoRepositorio productos)
{
    public async Task<List<MovimientoDto>> ObtenerAsync(int? productoId)
    {
        var lista = productoId is > 0
            ? await movimientos.ObtenerPorProductoAsync(productoId.Value)
            : await movimientos.ObtenerTodosAsync();
        return lista.Select(m => m.ADto()).ToList();
    }

    public async Task<MovimientoDto> ObtenerPorIdAsync(int id)
    {
        var movimiento = await movimientos.ObtenerPorIdAsync(id)
            ?? throw new RecursoNoEncontradoException($"No existe el movimiento con id {id}.");
        return movimiento.ADto();
    }

    public async Task<MovimientoDto> RegistrarAsync(MovimientoDto dto)
    {
        dto.Id = 0;
        var movimiento = dto.AModelo();

        var producto = await productos.ObtenerPorIdAsync(movimiento.ProductoId)
            ?? throw new RecursoNoEncontradoException($"No existe el producto con id {movimiento.ProductoId}.");

        if (movimiento.EsEntrada)
            producto.RegistrarEntrada(movimiento.Cantidad);
        else
            producto.RegistrarSalida(movimiento.Cantidad);

        var id = await movimientos.GuardarAsync(movimiento);
        return await ObtenerPorIdAsync(id);
    }
}
