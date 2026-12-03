using System.Text.Json.Serialization.Metadata;
using TechStock.Helpers;
using TechStock.Interfaces;
using TechStock.Models;

namespace TechStock.Services;

public abstract class ApiRepositorioBase<TModelo, TDto> : IRepositorio<TModelo>
    where TModelo : EntidadBase
    where TDto : class
{
    protected ApiRepositorioBase(ApiCliente api)
    {
        Api = api;
    }

    protected ApiCliente Api { get; }

    protected abstract string Recurso { get; }

    protected abstract JsonTypeInfo<TDto> TipoDto { get; }
    protected abstract JsonTypeInfo<List<TDto>> TipoLista { get; }

    protected abstract TModelo AModelo(TDto dto);
    protected abstract TDto ADto(TModelo modelo);

    public virtual async Task<List<TModelo>> ObtenerTodosAsync() =>
        ConvertirLista(await Api.GetAsync(Recurso, TipoLista));

    public async Task<TModelo?> ObtenerPorIdAsync(int id)
    {
        var dto = await Api.GetONuloAsync($"{Recurso}/{id}", TipoDto);
        return dto is null ? null : AModelo(dto);
    }

    public async Task<int> ContarAsync() => (await ObtenerTodosAsync()).Count;

    public virtual async Task<int> GuardarAsync(TModelo entidad)
    {
        ValidadorHelper.AsegurarValido(entidad);

        var respuesta = entidad.EsNueva
            ? await Api.PostAsync(Recurso, ADto(entidad), TipoDto, TipoDto)
            : await Api.PutAsync($"{Recurso}/{entidad.Id}", ADto(entidad), TipoDto, TipoDto);

        entidad.Id = AModelo(respuesta).Id;
        return entidad.Id;
    }

    public virtual Task<bool> EliminarAsync(int id) => Api.DeleteAsync($"{Recurso}/{id}");

    protected List<TModelo> ConvertirLista(IEnumerable<TDto> dtos) => dtos.Select(AModelo).ToList();
}
