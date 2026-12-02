using MySqlConnector;
using TechStock.Helpers;
using TechStock.Interfaces;
using TechStock.Models;

namespace TechStock.API.Data;

public abstract class RepositorioBase<T> : IRepositorio<T> where T : EntidadBase
{
    protected RepositorioBase(BaseDatos baseDatos)
    {
        Bd = baseDatos;
    }

    protected BaseDatos Bd { get; }

    protected abstract string Tabla { get; }

    protected abstract string ConsultaBase { get; }

    protected abstract string ColumnaId { get; }

    protected abstract string OrdenPredeterminado { get; }

    protected abstract T Mapear(MySqlDataReader lector);

    protected abstract Task<int> InsertarAsync(T entidad);

    protected abstract Task ActualizarAsync(T entidad);

    public virtual Task<List<T>> ObtenerTodosAsync() =>
        Bd.ConsultarAsync($"{ConsultaBase} ORDER BY {OrdenPredeterminado}", Mapear);

    public async Task<T?> ObtenerPorIdAsync(int id)
    {
        var lista = await Bd.ConsultarAsync($"{ConsultaBase} WHERE {ColumnaId} = @id", Mapear,
            new MySqlParameter("@id", id));
        return lista.FirstOrDefault();
    }

    public Task<int> ContarAsync() => Bd.EscalarAsync<int>($"SELECT COUNT(*) FROM {Tabla}");

    public async Task<int> GuardarAsync(T entidad)
    {
        ValidadorHelper.AsegurarValido(entidad);

        if (entidad.EsNueva)
            entidad.Id = await InsertarAsync(entidad);
        else
            await ActualizarAsync(entidad);

        return entidad.Id;
    }

    public virtual async Task<bool> EliminarAsync(int id)
    {
        var filas = await Bd.EjecutarAsync($"DELETE FROM {Tabla} WHERE id = @id", new MySqlParameter("@id", id));
        return filas > 0;
    }
}
