using System.Text.Json.Serialization.Metadata;
using TechStock.Models;

namespace TechStock.Services;

public class CategoriaApiService(ApiCliente api) : ApiRepositorioBase<Categoria, CategoriaDto>(api)
{
    protected override string Recurso => "api/categorias";
    protected override JsonTypeInfo<CategoriaDto> TipoDto => ApiJsonContext.Default.CategoriaDto;
    protected override JsonTypeInfo<List<CategoriaDto>> TipoLista => ApiJsonContext.Default.ListCategoriaDto;

    protected override Categoria AModelo(CategoriaDto dto) => dto.AModelo();
    protected override CategoriaDto ADto(Categoria modelo) => modelo.ADto();
}
