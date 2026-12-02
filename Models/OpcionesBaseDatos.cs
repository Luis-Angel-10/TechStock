using MySqlConnector;

namespace TechStock.API.Models;

public class OpcionesBaseDatos
{
    public const string Seccion = "BaseDatos";

    public string Servidor { get; set; } = "localhost";
    public uint Puerto { get; set; } = 3306;
    public string Nombre { get; set; } = "techstock";
    public string Usuario { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;

    public string? Url { get; set; }

    public MySqlSslMode ModoSsl { get; set; } = MySqlSslMode.Preferred;

    public uint TiempoEsperaConexion { get; set; } = 10;

    public string ConstruirCadenaConexion()
    {
        var constructor = new MySqlConnectionStringBuilder
        {
            Server = Servidor,
            Port = Puerto,
            Database = Nombre,
            UserID = Usuario,
            Password = Contrasena,
            SslMode = ModoSsl,
            ConnectionTimeout = TiempoEsperaConexion,
            AllowPublicKeyRetrieval = true
        };

        if (!string.IsNullOrWhiteSpace(Url))
            AplicarUrl(constructor, Url);

        if (string.IsNullOrWhiteSpace(constructor.UserID))
            throw new ConfiguracionBaseDatosException(
                "Falta el usuario de MySQL. Configure TechStock.API/dbconfig.json o la variable de entorno BaseDatos__Usuario (o BaseDatos__Url).");

        return constructor.ConnectionString;
    }

    public string DescribirDestino()
    {
        var constructor = new MySqlConnectionStringBuilder(ConstruirCadenaConexion());
        return $"{constructor.Server}:{constructor.Port}/{constructor.Database} (usuario {constructor.UserID}, SSL {constructor.SslMode})";
    }

    private static void AplicarUrl(MySqlConnectionStringBuilder constructor, string url)
    {
        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) || uri.Scheme is not ("mysql" or "mysqlx"))
            throw new ConfiguracionBaseDatosException("BaseDatos:Url debe tener el formato mysql://usuario:contraseña@servidor:puerto/base");

        constructor.Server = uri.Host;
        if (uri.Port > 0)
            constructor.Port = (uint)uri.Port;

        var baseDatos = uri.AbsolutePath.Trim('/');
        if (baseDatos.Length > 0)
            constructor.Database = Uri.UnescapeDataString(baseDatos);

        var partes = uri.UserInfo.Split(':', 2);
        if (partes[0].Length > 0)
            constructor.UserID = Uri.UnescapeDataString(partes[0]);
        if (partes.Length == 2)
            constructor.Password = Uri.UnescapeDataString(partes[1]);
    }
}

public class ConfiguracionBaseDatosException(string mensaje) : Exception(mensaje);
