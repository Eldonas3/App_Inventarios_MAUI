using System.Data;
using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventarios.Services;

public sealed class SolicitudService : ISolicitudService
{
    private readonly SqlConnectionFactory _connectionFactory;
    private readonly IActivoService _activoService;

    public SolicitudService(SqlConnectionFactory connectionFactory, IActivoService activoService)
    {
        _connectionFactory = connectionFactory;
        _activoService = activoService;
    }

    public async Task<IReadOnlyList<Solicitud>> ObtenerTodasAsync(CancellationToken cancellationToken = default)
    {
        const string consulta = """
            SELECT s.IdSolicitud, s.Estado, s.FechaSolicitud, s.Tipo, s.Motivo, s.MotivoRechazo,
                   e.IdEmpleado, e.Nombre, e.Apellidos, e.Departamento
            FROM Solicitudes AS s
            INNER JOIN Empleados AS e ON e.IdEmpleado = s.IdSolicitante
            ORDER BY s.FechaSolicitud DESC;
            """;
        List<Solicitud> solicitudes = new();
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using (SqlDataReader lector = await comando.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
        {
            while (await lector.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                solicitudes.Add(new Solicitud
                {
                    IdSolicitud = lector.GetInt32(0),
                    Estado = Enum.Parse<EstadoSolicitud>(lector.GetString(1)),
                    FechaSolicitud = lector.GetDateTime(2),
                    Tipo = Enum.Parse<TipoSolicitud>(lector.GetString(3)),
                    Motivo = TextoOpcional(lector, 4),
                    MotivoRechazo = TextoOpcional(lector, 5),
                    Solicitante = new Empleado
                    {
                        IdEmpleado = lector.GetInt32(6),
                        Nombre = lector.GetString(7),
                        Apellidos = lector.GetString(8),
                        Departamento = lector.GetString(9)
                    }
                });
            }
        }

        foreach (Solicitud solicitud in solicitudes)
        {
            if (solicitud.Tipo == TipoSolicitud.Ingreso)
            {
                IReadOnlyList<Activo> nuevos = await ObtenerActivosSolicitadosAsync(solicitud.IdSolicitud, cancellationToken).ConfigureAwait(false);
                solicitud.ActivosNuevos.AddRange(nuevos);
                continue;
            }

            List<int> ids = await ObtenerIdsActivosAsync(solicitud.IdSolicitud, cancellationToken).ConfigureAwait(false);
            foreach (int idActivo in ids)
            {
                Activo? activo = await _activoService.ObtenerPorIdAsync(idActivo, cancellationToken).ConfigureAwait(false);
                if (activo is not null) solicitud.ActivosNuevos.Add(activo);
            }
        }
        return solicitudes;
    }

    public async Task<int> CrearAsync(Solicitud solicitud, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(solicitud);
        solicitud.EnviarSolicitud();
        if (solicitud.Solicitante?.IdEmpleado is not > 0)
            throw new ArgumentException("La solicitud necesita un solicitante válido", nameof(solicitud));
        if (solicitud.Tipo != TipoSolicitud.Ingreso && solicitud.ActivosNuevos.Any(a => a.IdActivo <= 0))
            throw new ArgumentException("Todos los activos deben existir en el inventario", nameof(solicitud));

        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlTransaction transaccion = conexion.BeginTransaction();
        try
        {
            const string insertarSolicitud = """
                INSERT INTO Solicitudes (IdSolicitante, Estado, FechaSolicitud, Tipo, Motivo)
                OUTPUT INSERTED.IdSolicitud
                VALUES (@IdSolicitante, 'Pendiente', @FechaSolicitud, @Tipo, @Motivo);
                """;
            await using SqlCommand comando = new(insertarSolicitud, conexion, transaccion);
            comando.Parameters.Add("@IdSolicitante", SqlDbType.Int).Value = solicitud.Solicitante.IdEmpleado;
            comando.Parameters.Add("@FechaSolicitud", SqlDbType.DateTime).Value = solicitud.FechaSolicitud;
            comando.Parameters.Add("@Tipo", SqlDbType.NVarChar, 12).Value = solicitud.Tipo.ToString();
            comando.Parameters.Add("@Motivo", SqlDbType.NVarChar, 250).Value = (object?)solicitud.Motivo ?? DBNull.Value;
            solicitud.IdSolicitud = Convert.ToInt32(await comando.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false));

            foreach (Activo activo in solicitud.ActivosNuevos)
            {
                if (solicitud.Tipo == TipoSolicitud.Ingreso)
                    await InsertarActivoSolicitadoAsync(conexion, transaccion, solicitud.IdSolicitud, activo, cancellationToken).ConfigureAwait(false);
                else
                    await InsertarRelacionActivoAsync(conexion, transaccion, solicitud.IdSolicitud, activo.IdActivo, cancellationToken).ConfigureAwait(false);
            }
            await transaccion.CommitAsync(cancellationToken).ConfigureAwait(false);
            return solicitud.IdSolicitud;
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    public async Task AutorizarAsync(int idSolicitud, JefeInformatica jefe, CancellationToken cancellationToken = default)
    {
        Solicitud solicitud = await ObtenerPorIdAsync(idSolicitud, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("La solicitud ya no existe");
        if (!jefe.AutorizarEntrada(solicitud))
            throw new InvalidOperationException("Solo se pueden autorizar solicitudes pendientes");

        if (solicitud.Tipo == TipoSolicitud.Ingreso)
        {
            foreach (Activo activo in solicitud.ActivosNuevos)
            {
                activo.Estado = EstadoActivo.Disponible;
                await _activoService.CrearAsync(activo, cancellationToken).ConfigureAwait(false);
            }
        }
        await ActualizarEstadoAsync(solicitud, cancellationToken).ConfigureAwait(false);
    }

    public async Task RechazarAsync(int idSolicitud, JefeInformatica jefe, string motivo, CancellationToken cancellationToken = default)
    {
        Solicitud solicitud = await ObtenerPorIdAsync(idSolicitud, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("La solicitud ya no existe");
        jefe.RechazarSolicitud(solicitud, motivo);
        await ActualizarEstadoAsync(solicitud, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Solicitud?> ObtenerPorIdAsync(int idSolicitud, CancellationToken cancellationToken)
    {
        IReadOnlyList<Solicitud> solicitudes = await ObtenerTodasAsync(cancellationToken).ConfigureAwait(false);
        return solicitudes.FirstOrDefault(s => s.IdSolicitud == idSolicitud);
    }

    private async Task ActualizarEstadoAsync(Solicitud solicitud, CancellationToken cancellationToken)
    {
        const string consulta = """
            UPDATE Solicitudes SET Estado = @Estado, MotivoRechazo = @MotivoRechazo
            WHERE IdSolicitud = @IdSolicitud AND Estado = 'Pendiente';
            """;
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 12).Value = solicitud.Estado.ToString();
        comando.Parameters.Add("@MotivoRechazo", SqlDbType.NVarChar, 250).Value = (object?)solicitud.MotivoRechazo ?? DBNull.Value;
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = solicitud.IdSolicitud;
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        if (await comando.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false) == 0)
            throw new InvalidOperationException("La solicitud fue modificada por otro usuario");
    }

    private static async Task InsertarRelacionActivoAsync(SqlConnection conexion, SqlTransaction transaccion, int idSolicitud, int idActivo, CancellationToken cancellationToken)
    {
        await using SqlCommand comando = new(
            "INSERT INTO SolicitudesActivos (IdSolicitud, IdActivo) VALUES (@IdSolicitud, @IdActivo);", conexion, transaccion);
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        comando.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
        await comando.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task InsertarActivoSolicitadoAsync(SqlConnection conexion, SqlTransaction transaccion, int idSolicitud, Activo activo, CancellationToken cancellationToken)
    {
        if (activo.BodegaActual?.IdBodega is not > 0)
            throw new ArgumentException("Cada activo solicitado necesita una bodega", nameof(activo));
        const string consulta = """
            INSERT INTO SolicitudesNuevosActivos (
                IdSolicitud, Nombre, Color, TipoAdquisicion, FechaAdquisicion, IdBodega, TipoActivo,
                Modelo, NoSerie, Marca, EsFuncional, TipoEquipoRed, NoPuertosEthernet,
                Material, Alto, Largo, Ancho)
            VALUES (
                @IdSolicitud, @Nombre, @Color, @TipoAdquisicion, @FechaAdquisicion, @IdBodega, @TipoActivo,
                @Modelo, @NoSerie, @Marca, @EsFuncional, @TipoEquipoRed, @NoPuertosEthernet,
                @Material, @Alto, @Largo, @Ancho);
            """;
        await using SqlCommand comando = new(consulta, conexion, transaccion);
        AgregarParametrosActivo(comando, activo);
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        await comando.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<Activo>> ObtenerActivosSolicitadosAsync(int idSolicitud, CancellationToken cancellationToken)
    {
        const string consulta = """
            SELECT s.*, b.Nombre AS NombreBodega, b.Tipo AS TipoBodega
            FROM SolicitudesNuevosActivos AS s
            INNER JOIN Bodegas AS b ON b.IdBodega = s.IdBodega
            WHERE s.IdSolicitud = @IdSolicitud
            ORDER BY s.IdSolicitudActivo;
            """;
        List<Activo> activos = new();
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlDataReader lector = await comando.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await lector.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            string tipo = lector.GetString(lector.GetOrdinal("TipoActivo"));
            Activo activo = tipo switch
            {
                "EquipoRed" => new EquipoRed(),
                "Oficina" => new ActivoOficina(),
                _ => new Electronico()
            };
            activo.Nombre = lector.GetString(lector.GetOrdinal("Nombre"));
            activo.Color = TextoOpcional(lector, "Color");
            activo.TipoAdquisicion = Enum.Parse<TipoAdquisicion>(lector.GetString(lector.GetOrdinal("TipoAdquisicion")));
            activo.FechaDeAdquisicion = lector.GetDateTime(lector.GetOrdinal("FechaAdquisicion"));
            activo.Estado = EstadoActivo.Disponible;
            activo.BodegaActual = new Bodega
            {
                IdBodega = lector.GetInt32(lector.GetOrdinal("IdBodega")),
                Nombre = lector.GetString(lector.GetOrdinal("NombreBodega")),
                Tipo = Enum.Parse<TipoBodega>(lector.GetString(lector.GetOrdinal("TipoBodega")))
            };
            if (activo is Electronico electronico)
            {
                electronico.Modelo = TextoOpcional(lector, "Modelo");
                electronico.NoSerie = TextoOpcional(lector, "NoSerie");
                electronico.Marca = TextoOpcional(lector, "Marca");
                electronico.EsFuncional = !lector.IsDBNull(lector.GetOrdinal("EsFuncional")) && lector.GetBoolean(lector.GetOrdinal("EsFuncional"));
            }
            if (activo is EquipoRed equipoRed)
            {
                equipoRed.TipoEquipoRed = TextoOpcional(lector, "TipoEquipoRed");
                if (!lector.IsDBNull(lector.GetOrdinal("NoPuertosEthernet")))
                    equipoRed.NoPuertosEthernet = lector.GetInt32(lector.GetOrdinal("NoPuertosEthernet"));
            }
            if (activo is ActivoOficina oficina)
            {
                oficina.TipoActivo = "Oficina";
                oficina.Material = TextoOpcional(lector, "Material");
                oficina.Alto = DecimalOpcional(lector, "Alto");
                oficina.Largo = DecimalOpcional(lector, "Largo");
                oficina.Ancho = DecimalOpcional(lector, "Ancho");
            }
            activos.Add(activo);
        }
        return activos;
    }

    private static void AgregarParametrosActivo(SqlCommand comando, Activo activo)
    {
        Electronico? electronico = activo as Electronico;
        EquipoRed? equipoRed = activo as EquipoRed;
        ActivoOficina? oficina = activo as ActivoOficina;
        comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = activo.Nombre;
        comando.Parameters.Add("@Color", SqlDbType.NVarChar, 10).Value = (object?)activo.Color ?? DBNull.Value;
        comando.Parameters.Add("@TipoAdquisicion", SqlDbType.NVarChar, 10).Value = activo.TipoAdquisicion.ToString();
        comando.Parameters.Add("@FechaAdquisicion", SqlDbType.Date).Value = activo.FechaDeAdquisicion;
        comando.Parameters.Add("@IdBodega", SqlDbType.Int).Value = activo.BodegaActual!.IdBodega;
        comando.Parameters.Add("@TipoActivo", SqlDbType.NVarChar, 15).Value = activo switch
        {
            EquipoRed => "EquipoRed",
            Electronico => "Electronico",
            ActivoOficina => "Oficina",
            _ => throw new InvalidOperationException("Tipo de activo no soportado")
        };
        comando.Parameters.Add("@Modelo", SqlDbType.NVarChar, 50).Value = (object?)electronico?.Modelo ?? DBNull.Value;
        comando.Parameters.Add("@NoSerie", SqlDbType.NVarChar, 50).Value = (object?)electronico?.NoSerie ?? DBNull.Value;
        comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = (object?)electronico?.Marca ?? DBNull.Value;
        comando.Parameters.Add("@EsFuncional", SqlDbType.Bit).Value = (object?)electronico?.EsFuncional ?? DBNull.Value;
        comando.Parameters.Add("@TipoEquipoRed", SqlDbType.NVarChar, 30).Value = (object?)equipoRed?.TipoEquipoRed ?? DBNull.Value;
        comando.Parameters.Add("@NoPuertosEthernet", SqlDbType.Int).Value = equipoRed is null ? DBNull.Value : equipoRed.NoPuertosEthernet;
        comando.Parameters.Add("@Material", SqlDbType.NVarChar, 40).Value = (object?)oficina?.Material ?? DBNull.Value;
        comando.Parameters.Add("@Alto", SqlDbType.Decimal).Value = oficina is null ? DBNull.Value : oficina.Alto;
        comando.Parameters.Add("@Largo", SqlDbType.Decimal).Value = oficina is null ? DBNull.Value : oficina.Largo;
        comando.Parameters.Add("@Ancho", SqlDbType.Decimal).Value = oficina is null ? DBNull.Value : oficina.Ancho;
    }

    private static string? TextoOpcional(SqlDataReader lector, int indice) =>
        lector.IsDBNull(indice) ? null : lector.GetString(indice);

    private static string? TextoOpcional(SqlDataReader lector, string columna)
    {
        int indice = lector.GetOrdinal(columna);
        return lector.IsDBNull(indice) ? null : lector.GetString(indice);
    }

    private static double DecimalOpcional(SqlDataReader lector, string columna)
    {
        int indice = lector.GetOrdinal(columna);
        return lector.IsDBNull(indice) ? 0 : (double)lector.GetDecimal(indice);
    }

    private async Task<List<int>> ObtenerIdsActivosAsync(int idSolicitud, CancellationToken cancellationToken)
    {
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(
            "SELECT IdActivo FROM SolicitudesActivos WHERE IdSolicitud = @IdSolicitud;", conexion);
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlDataReader lector = await comando.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        List<int> ids = new();
        while (await lector.ReadAsync(cancellationToken).ConfigureAwait(false)) ids.Add(lector.GetInt32(0));
        return ids;
    }
}
