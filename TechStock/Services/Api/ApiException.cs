using System.Net;

namespace TechStock.Services;

public class ApiException : Exception
{
    public ApiException(string mensaje, HttpStatusCode? codigoEstado = null, Exception? interna = null)
        : base(mensaje, interna)
    {
        CodigoEstado = codigoEstado;
    }

    public HttpStatusCode? CodigoEstado { get; }

    public bool SinConexion => CodigoEstado is null;
}
