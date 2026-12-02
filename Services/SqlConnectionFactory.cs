using Microsoft.Data.SqlClient;

namespace Inventarios.Services;

public sealed class SqlConnectionFactory
{
    public const string NombreVariableConexion = "INVENTARIOS_CONNECTION_STRING";
    private readonly Lazy<string> _cadenaConexion;

    public SqlConnectionFactory()
    {
        _cadenaConexion = new Lazy<string>(() =>
            Environment.GetEnvironmentVariable(NombreVariableConexion)
            ?? throw new InvalidOperationException(
                $"Configura la variable de entorno {NombreVariableConexion} con la cadena de conexión a SQL Server"));
    }

    public SqlConnection CrearConexion() => new(_cadenaConexion.Value);
}
