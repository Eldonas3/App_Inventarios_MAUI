using System.Data;
using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventarios.Services;

public sealed class MovimientoService : IMovimientoService
{
    private readonly SqlConnectionFactory _connectionFactory;

    public MovimientoService(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<Movimiento>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
    {
        const string consulta = """
            SELECT m.IdMovimiento, m.Tipo, m.Fecha, a.IdActivo, a.Nombre,
                   ur.IdUsuario, ur.NombreUsuario, ur.Rol,
                   ua.IdUsuario, ua.NombreUsuario, ua.Rol
            FROM Movimientos AS m
            INNER JOIN Activos AS a ON a.IdActivo = m.IdActivo
            INNER JOIN Usuarios AS ur ON ur.IdUsuario = m.IdRegistradoPor
            LEFT JOIN Usuarios AS ua ON ua.IdUsuario = m.IdAutorizadoPor
            ORDER BY m.Fecha DESC;
            """;
        List<Movimiento> movimientos = new();
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlDataReader lector = await comando.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await lector.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            movimientos.Add(new Movimiento
            {
                IdMovimiento = lector.GetInt32(0),
                Tipo = Enum.Parse<TipoMovimiento>(lector.GetString(1)),
                Fecha = lector.GetDateTime(2),
                Activo = new ActivoOficina { IdActivo = lector.GetInt32(3), Nombre = lector.GetString(4) },
                RegistradoPor = MapearUsuario(lector, 5),
                AutorizadoPor = lector.IsDBNull(8) ? null : MapearUsuario(lector, 8)
            });
        }
        return movimientos;
    }

    public async Task<IReadOnlyList<Empleado>> ObtenerEmpleadosAsync(CancellationToken cancellationToken = default)
    {
        List<Empleado> empleados = new();
        const string consulta = "SELECT IdEmpleado, Nombre, Apellidos, Departamento FROM Empleados ORDER BY Nombre, Apellidos;";
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlDataReader lector = await comando.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await lector.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            empleados.Add(new Empleado
            {
                IdEmpleado = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Apellidos = lector.GetString(2),
                Departamento = lector.GetString(3)
            });
        }
        return empleados;
    }

    public async Task<int> RegistrarAsync(Movimiento movimiento, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(movimiento);
        if (movimiento.Activo?.IdActivo is not > 0 || movimiento.RegistradoPor?.IdUsuario is not > 0)
            throw new ArgumentException("El movimiento necesita un activo y un usuario válidos", nameof(movimiento));

        const string consulta = """
            INSERT INTO Movimientos (IdActivo, Tipo, Fecha, IdRegistradoPor, IdAutorizadoPor)
            OUTPUT INSERTED.IdMovimiento
            VALUES (@IdActivo, @Tipo, @Fecha, @IdRegistradoPor, @IdAutorizadoPor);
            """;
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        comando.Parameters.Add("@IdActivo", SqlDbType.Int).Value = movimiento.Activo.IdActivo;
        comando.Parameters.Add("@Tipo", SqlDbType.NVarChar, 12).Value = movimiento.Tipo.ToString();
        comando.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = movimiento.Fecha;
        comando.Parameters.Add("@IdRegistradoPor", SqlDbType.Int).Value = movimiento.RegistradoPor.IdUsuario;
        comando.Parameters.Add("@IdAutorizadoPor", SqlDbType.Int).Value = (object?)movimiento.AutorizadoPor?.IdUsuario ?? DBNull.Value;
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        movimiento.IdMovimiento = Convert.ToInt32(await comando.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false));
        return movimiento.IdMovimiento;
    }

    public Task AsignarAsync(int idActivo, int idEmpleado, Usuario registradoPor, CancellationToken cancellationToken = default) =>
        EjecutarOperacionAsync(idActivo, registradoPor, TipoMovimiento.Asignacion, async (conexion, transaccion, token) =>
        {
            await using SqlCommand comando = new(
                "UPDATE Activos SET Estado = 'Disponible' WHERE IdActivo = @IdActivo AND Estado = 'Disponible';",
                conexion, transaccion);
            comando.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
        }, cancellationToken, async (conexion, transaccion, token) =>
        {
            await using SqlCommand asignacion = new(
                "INSERT INTO Asignaciones (IdActivo, IdEmpleado, FechaAsignacion) VALUES (@IdActivo, @IdEmpleado, @Fecha);",
                conexion, transaccion);
            asignacion.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            asignacion.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = idEmpleado;
            asignacion.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = DateTime.Now;
            await asignacion.ExecuteNonQueryAsync(token).ConfigureAwait(false);

            await using SqlCommand actualizar = new(
                "UPDATE Activos SET Estado = 'Asignado' WHERE IdActivo = @IdActivo AND Estado = 'Disponible';",
                conexion, transaccion);
            actualizar.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            if (await actualizar.ExecuteNonQueryAsync(token).ConfigureAwait(false) == 0)
                throw new InvalidOperationException("Solo se pueden asignar activos disponibles");
        });

    public Task RetirarAsync(int idActivo, Usuario registradoPor, CancellationToken cancellationToken = default) =>
        EjecutarOperacionAsync(idActivo, registradoPor, TipoMovimiento.Retiro, null, cancellationToken, async (conexion, transaccion, token) =>
        {
            await using SqlCommand cerrar = new(
                "UPDATE Asignaciones SET FechaRetiro = @Fecha WHERE IdActivo = @IdActivo AND FechaRetiro IS NULL;",
                conexion, transaccion);
            cerrar.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            cerrar.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = DateTime.Now;
            if (await cerrar.ExecuteNonQueryAsync(token).ConfigureAwait(false) == 0)
                throw new InvalidOperationException("El activo no tiene una asignación activa");

            await using SqlCommand actualizar = new(
                "UPDATE Activos SET Estado = 'Disponible' WHERE IdActivo = @IdActivo AND Estado = 'Asignado';",
                conexion, transaccion);
            actualizar.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            await actualizar.ExecuteNonQueryAsync(token).ConfigureAwait(false);
        });

    public Task DarBajaAsync(int idActivo, Usuario registradoPor, CancellationToken cancellationToken = default) =>
        EjecutarOperacionAsync(idActivo, registradoPor, TipoMovimiento.Baja, null, cancellationToken, async (conexion, transaccion, token) =>
        {
            await using SqlCommand cerrar = new(
                "UPDATE Asignaciones SET FechaRetiro = @Fecha WHERE IdActivo = @IdActivo AND FechaRetiro IS NULL;",
                conexion, transaccion);
            cerrar.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            cerrar.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = DateTime.Now;
            await cerrar.ExecuteNonQueryAsync(token).ConfigureAwait(false);

            await using SqlCommand actualizar = new(
                "UPDATE Activos SET Estado = 'Baja', IdBodega = (SELECT TOP 1 IdBodega FROM Bodegas WHERE Tipo = 'DeBajas') WHERE IdActivo = @IdActivo;",
                conexion, transaccion);
            actualizar.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            await actualizar.ExecuteNonQueryAsync(token).ConfigureAwait(false);
        });

    private async Task EjecutarOperacionAsync(
        int idActivo,
        Usuario registradoPor,
        TipoMovimiento tipo,
        Func<SqlConnection, SqlTransaction, CancellationToken, Task>? validar,
        CancellationToken cancellationToken,
        Func<SqlConnection, SqlTransaction, CancellationToken, Task> operacion)
    {
        ArgumentNullException.ThrowIfNull(registradoPor);
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlTransaction transaccion = conexion.BeginTransaction();
        try
        {
            if (validar is not null) await validar(conexion, transaccion, cancellationToken).ConfigureAwait(false);
            await operacion(conexion, transaccion, cancellationToken).ConfigureAwait(false);
            await using SqlCommand movimiento = new("""
                INSERT INTO Movimientos (IdActivo, Tipo, Fecha, IdRegistradoPor, IdAutorizadoPor)
                VALUES (@IdActivo, @Tipo, @Fecha, @IdRegistradoPor, NULL);
                """, conexion, transaccion);
            movimiento.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            movimiento.Parameters.Add("@Tipo", SqlDbType.NVarChar, 12).Value = tipo.ToString();
            movimiento.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = DateTime.Now;
            movimiento.Parameters.Add("@IdRegistradoPor", SqlDbType.Int).Value = registradoPor.IdUsuario;
            await movimiento.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            await transaccion.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    private static Usuario MapearUsuario(SqlDataReader lector, int indice)
    {
        string rol = lector.GetString(indice + 2);
        Usuario usuario = rol == "Jefe" ? new JefeInformatica() : new TecnicoInformatica();
        usuario.IdUsuario = lector.GetInt32(indice);
        usuario.NombreUsuario = lector.GetString(indice + 1);
        return usuario;
    }
}
