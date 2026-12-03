using System.Text.Json.Serialization.Metadata;
using TechStock.Models;

namespace TechStock.Services;

public class MovimientoApiService(ApiCliente api) : ApiRepositorioBase<MovimientoInventario, MovimientoDto>(api)
{
    protected override string Recurso => "api/movimientos";
    protected override JsonTypeInfo<MovimientoDto> TipoDto => ApiJsonContext.Default.MovimientoDto;
    protected override JsonTypeInfo<List<MovimientoDto>> TipoLista => ApiJsonContext.Default.ListMovimientoDto;

    protected override MovimientoInventario AModelo(MovimientoDto dto) => dto.AModelo();
    protected override MovimientoDto ADto(MovimientoInventario modelo) => modelo.ADto();

    public async Task<List<MovimientoInventario>> ObtenerPorProductoAsync(int productoId) =>
        ConvertirLista(await Api.GetAsync($"{Recurso}?productoId={productoId}", TipoLista));

    public override Task<int> GuardarAsync(MovimientoInventario movimiento) =>
        movimiento.EsNueva
            ? base.GuardarAsync(movimiento)
            : throw new InvalidOperationException(
                "Los movimientos de inventario no se modifican. Registre un movimiento contrario para corregirlo.");

    public override Task<bool> EliminarAsync(int id) =>
        throw new InvalidOperationException(
            "Los movimientos de inventario no se eliminan individualmente para conservar el historial.");
}
