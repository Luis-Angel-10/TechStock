using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using TechStock.API.Models;

namespace TechStock.API.Services;

public class ManejadorExcepciones(ILogger<ManejadorExcepciones> registro) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken token)
    {
        var (estado, titulo, detalle) = Clasificar(excepcion);

        if (estado >= 500)
            registro.LogError(excepcion, "Error al procesar {Metodo} {Ruta}", contexto.Request.Method, contexto.Request.Path);
        else
            registro.LogInformation("{Metodo} {Ruta} → {Estado}: {Detalle}", contexto.Request.Method, contexto.Request.Path, estado, detalle);

        contexto.Response.StatusCode = estado;
        await contexto.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = detalle,
            Instance = contexto.Request.Path
        }, token);
        return true;
    }

    private static (int Estado, string Titulo, string Detalle) Clasificar(Exception ex) => ex switch
    {
        RecursoNoEncontradoException => (StatusCodes.Status404NotFound, "No encontrado", ex.Message),
        ArgumentException => (StatusCodes.Status400BadRequest, "Datos no válidos", ex.Message),
        ConfiguracionBaseDatosException =>
            (StatusCodes.Status503ServiceUnavailable, "Base de datos no configurada", ex.Message),
        InvalidOperationException => (StatusCodes.Status409Conflict, "Operación no permitida", ex.Message),
        MySqlException mysql => ClasificarMySql(mysql),
        _ => (StatusCodes.Status500InternalServerError, "Error interno",
              "Ocurrió un error inesperado en la API. Revise el registro del servidor.")
    };

    private static (int, string, string) ClasificarMySql(MySqlException ex) => ex.Number switch
    {
        1062 => (409, "Registro duplicado", "Ya existe un registro con ese nombre."),
        1451 or 1217 => (409, "Registro en uso", "No se puede eliminar porque existen registros relacionados."),
        1452 or 1216 => (400, "Relación no válida", "El registro relacionado (categoría o producto) ya no existe."),
        3819 => (400, "Restricción CHECK", "MySQL rechazó el dato porque no cumple una restricción CHECK."),
        1045 => (503, "Base de datos no disponible", "MySQL rechazó el usuario o la contraseña configurados en la API."),
        1049 => (503, "Base de datos no disponible", "No existe la base de datos 'techstock'. Ejecute el script database/01_techstock.sql."),
        1042 or 2002 or 2003 => (503, "Base de datos no disponible",
            "La API no pudo conectarse con el servidor MySQL. Verifique que el servicio esté iniciado y la configuración de la API."),
        _ when ex.ErrorCode == MySqlErrorCode.UnableToConnectToHost =>
            (503, "Base de datos no disponible",
             "La API no pudo conectarse con el servidor MySQL. Verifique que el servicio esté iniciado y la configuración de la API."),
        _ => (500, "Error de MySQL", $"Error de MySQL ({ex.Number}).")
    };
}
