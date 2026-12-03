using System.Text.Json;
using System.Text.Json.Serialization;
using TechStock.Helpers;
using TechStock.Models;

namespace TechStock.Services;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ConfiguracionApi))]
[JsonSerializable(typeof(ProblemaApi))]
[JsonSerializable(typeof(EstadoApiDto))]
[JsonSerializable(typeof(ProductoDto))]
[JsonSerializable(typeof(List<ProductoDto>))]
[JsonSerializable(typeof(CategoriaDto))]
[JsonSerializable(typeof(List<CategoriaDto>))]
[JsonSerializable(typeof(MovimientoDto))]
[JsonSerializable(typeof(List<MovimientoDto>))]
[JsonSerializable(typeof(List<ProductoCategoriaReporte>))]
[JsonSerializable(typeof(List<ResumenCategoriaReporte>))]
internal partial class ApiJsonContext : JsonSerializerContext
{
}

public class ProblemaApi
{
    public int? Status { get; set; }
    public string? Title { get; set; }
    public string? Detail { get; set; }
}
