using System.Data;
using Inventarios.Models;
using Inventarios.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventarios.Services;

public sealed class SqlUsuarioRepository : IUsuarioRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public SqlUsuarioRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default)
    {
        const string consulta = """
            SELECT u.IdUsuario, u.NombreUsuario, u.PassWordHash, u.Rol, u.Activo,
                   e.IdEmpleado, e.Nombre, e.Apellidos, e.Departamento
            FROM Usuarios AS u
            LEFT JOIN Empleados AS e ON e.IdUsuario = u.IdUsuario
            WHERE u.NombreUsuario = @NombreUsuario;
            """;

        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        comando.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 50).Value = nombreUsuario;

        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlDataReader lector = await comando.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (!await lector.ReadAsync(cancellationToken).ConfigureAwait(false)) return null;

        string rol = lector.GetString(lector.GetOrdinal("Rol"));
        Usuario usuario = rol switch
        {
            "Jefe" => new JefeInformatica(),
            "Tecnico" => new TecnicoInformatica(),
            _ => throw new InvalidOperationException($"El rol '{rol}' no está soportado")
        };

        usuario.IdUsuario = lector.GetInt32(lector.GetOrdinal("IdUsuario"));
        usuario.NombreUsuario = lector.GetString(lector.GetOrdinal("NombreUsuario"));
        usuario.PassWordHash = lector.GetString(lector.GetOrdinal("PassWordHash"));
        usuario.Activo = lector.GetBoolean(lector.GetOrdinal("Activo"));

        if (usuario is Empleado empleado)
        {
            empleado.IdEmpleado = lector.IsDBNull(lector.GetOrdinal("IdEmpleado"))
                ? 0
                : lector.GetInt32(lector.GetOrdinal("IdEmpleado"));
            empleado.Nombre = ObtenerTexto(lector, "Nombre");
            empleado.Apellidos = ObtenerTexto(lector, "Apellidos");
            empleado.Departamento = ObtenerTexto(lector, "Departamento");
        }

        if (usuario is EmpleadoInformatica empleadoInformatica)
            empleadoInformatica.Puesto = rol;

        return usuario;
    }

    private static string ObtenerTexto(SqlDataReader lector, string columna)
    {
        int indice = lector.GetOrdinal(columna);
        return lector.IsDBNull(indice) ? string.Empty : lector.GetString(indice);
    }
}
