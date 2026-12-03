using System.Text.Json.Serialization.Metadata;
using TechStock.Models;

namespace TechStock.Services;

public class ProductoApiService(ApiCliente api) : ApiRepositorioBase<ElementoInventario, ProductoDto>(api)
{
    protected override string Recurso => "api/productos";
    protected override JsonTypeInfo<ProductoDto> TipoDto => ApiJsonContext.Default.ProductoDto;
    protected override JsonTypeInfo<List<ProductoDto>> TipoLista => ApiJsonContext.Default.ListProductoDto;

    protected override ElementoInventario AModelo(ProductoDto dto) => dto.AModelo();
    protected override ProductoDto ADto(ElementoInventario modelo) => modelo.ADto();

    public async Task<List<ElementoInventario>> BuscarAsync(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return await ObtenerTodosAsync();

        var ruta = $"{Recurso}?buscar={Uri.EscapeDataString(texto.Trim())}";
        return ConvertirLista(await Api.GetAsync(ruta, TipoLista));
    }
}
