using TechStock.Models;

namespace TechStock.Interfaces;

public interface IRepositorio<T> where T : EntidadBase
{
    Task<List<T>> ObtenerTodosAsync();
    Task<T?> ObtenerPorIdAsync(int id);
    Task<int> GuardarAsync(T entidad);
    Task<bool> EliminarAsync(int id);
    Task<int> ContarAsync();
}
