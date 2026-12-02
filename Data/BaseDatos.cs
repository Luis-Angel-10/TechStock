using Microsoft.Extensions.Options;
using MySqlConnector;
using TechStock.API.Models;

namespace TechStock.API.Data;

public class BaseDatos
{
    private readonly Lazy<string> _cadenaConexion;

    public BaseDatos(IOptions<OpcionesBaseDatos> opciones)
    {
        _cadenaConexion = new Lazy<string>(() => opciones.Value.ConstruirCadenaConexion());
        NombreBaseDatos = opciones.Value.Nombre;
    }

    public string NombreBaseDatos { get; }

    public async Task<MySqlConnection> AbrirConexionAsync()
    {
        var conexion = new MySqlConnection(_cadenaConexion.Value);
        try
        {
            await conexion.OpenAsync();
            return conexion;
        }
        catch
        {
            await conexion.DisposeAsync();
            throw;
        }
    }

    public async Task<(string Version, string BaseDatos)> ObtenerEstadoServidorAsync()
    {
        await using var conexion = await AbrirConexionAsync();
        return (conexion.ServerVersion, conexion.Database);
    }

    public async Task<List<T>> ConsultarAsync<T>(string sql, Func<MySqlDataReader, T> mapear, params MySqlParameter[] parametros)
    {
        await using var conexion = await AbrirConexionAsync();
        await using var comando = CrearComando(conexion, null, sql, parametros);
        await using var lector = await comando.ExecuteReaderAsync();

        var resultado = new List<T>();
        while (await lector.ReadAsync())
            resultado.Add(mapear(lector));
        return resultado;
    }

    public async Task<T> EscalarAsync<T>(string sql, params MySqlParameter[] parametros)
    {
        await using var conexion = await AbrirConexionAsync();
        await using var comando = CrearComando(conexion, null, sql, parametros);
        var valor = await comando.ExecuteScalarAsync();
        return ConvertirEscalar<T>(valor);
    }

    public async Task<int> EjecutarAsync(string sql, params MySqlParameter[] parametros)
    {
        await using var conexion = await AbrirConexionAsync();
        await using var comando = CrearComando(conexion, null, sql, parametros);
        return await comando.ExecuteNonQueryAsync();
    }

    public async Task<T> EjecutarEnTransaccionAsync<T>(Func<MySqlConnection, MySqlTransaction, Task<T>> operaciones)
    {
        await using var conexion = await AbrirConexionAsync();
        await using var transaccion = await conexion.BeginTransactionAsync();
        try
        {
            var resultado = await operaciones(conexion, transaccion);
            await transaccion.CommitAsync();
            return resultado;
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public static MySqlCommand CrearComando(MySqlConnection conexion, MySqlTransaction? transaccion,
        string sql, params MySqlParameter[] parametros)
    {
        var comando = new MySqlCommand(sql, conexion, transaccion);
        comando.Parameters.AddRange(parametros);
        return comando;
    }

    public static T ConvertirEscalar<T>(object? valor)
    {
        if (valor is null || valor is DBNull)
            return default!;
        return (T)Convert.ChangeType(valor, typeof(T));
    }

    public static object ValorONulo(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? DBNull.Value : texto.Trim();
}
