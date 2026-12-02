using MySqlConnector;

namespace TechStock.API.Data;

public static class LectorExtensiones
{
    public static string TextoONulo(this MySqlDataReader lector, string columna)
    {
        var indice = lector.GetOrdinal(columna);
        return lector.IsDBNull(indice) ? string.Empty : lector.GetString(indice);
    }

    public static int? EnteroONulo(this MySqlDataReader lector, string columna)
    {
        var indice = lector.GetOrdinal(columna);
        return lector.IsDBNull(indice) ? null : lector.GetInt32(indice);
    }
}
