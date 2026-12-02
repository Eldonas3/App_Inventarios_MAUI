using System.Data;
using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventarios.Services;

public sealed class ActivoService : IActivoService
{
    private const string ConsultaBase = """
        SELECT a.*, b.Nombre AS NombreBodega, b.Tipo AS TipoBodega
        FROM Activos AS a
        INNER JOIN Bodegas AS b ON b.IdBodega = a.IdBodega
        """;

    private readonly SqlConnectionFactory _connectionFactory;
    private readonly IAuthService _authService;

    public ActivoService(SqlConnectionFactory connectionFactory, IAuthService authService)
    {
        _connectionFactory = connectionFactory;
        _authService = authService;
    }

    public Task<IReadOnlyList<Activo>> ObtenerTodosAsync(string? texto = null, EstadoActivo? estado = null, string? tipo = null, IProgress<int>? progreso = null, CancellationToken cancellationToken = default)
    {
        string consulta = ConsultaBase + "\n" + """
            WHERE (@Texto IS NULL OR a.Nombre LIKE @Busqueda OR a.NoSerie LIKE @Busqueda OR a.Marca LIKE @Busqueda)
              AND (@Estado IS NULL OR a.Estado = @Estado)
              AND (@Tipo IS NULL OR a.TipoActivo = @Tipo)
            ORDER BY a.Nombre;
            """;
        return EjecutarConsultaAsync(consulta, comando =>
        {
            string? textoNormalizado = string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
            comando.Parameters.Add("@Texto", SqlDbType.NVarChar, 80).Value = (object?)textoNormalizado ?? DBNull.Value;
            comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 82).Value = (object?)($"%{textoNormalizado}%") ?? DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 12).Value = (object?)estado?.ToString() ?? DBNull.Value;
            comando.Parameters.Add("@Tipo", SqlDbType.NVarChar, 15).Value = (object?)tipo ?? DBNull.Value;
        }, progreso, cancellationToken);
    }

    public async Task<Activo?> ObtenerPorIdAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Activo> activos = await EjecutarConsultaAsync(
            ConsultaBase + " WHERE a.IdActivo = @IdActivo;",
            comando => comando.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        return activos.FirstOrDefault();
    }

    public async Task<Activo?> ObtenerPorNoSerieAsync(string noSerie, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Activo> activos = await ObtenerTodosAsync(noSerie, cancellationToken: cancellationToken).ConfigureAwait(false);
        return activos.FirstOrDefault(a => string.Equals(
            (a as Electronico)?.NoSerie, noSerie.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IReadOnlyList<Bodega>> ObtenerBodegasAsync(CancellationToken cancellationToken = default)
    {
        const string consulta = "SELECT IdBodega, Nombre, Tipo FROM Bodegas ORDER BY Nombre;";
        List<Bodega> bodegas = new();
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlDataReader lector = await comando.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await lector.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            bodegas.Add(new Bodega
            {
                IdBodega = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Tipo = Enum.Parse<TipoBodega>(lector.GetString(2))
            });
        }
        return bodegas;
    }

    public async Task<int> CrearAsync(Activo activo, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(activo);
        Usuario usuario = _authService.UsuarioActual
            ?? throw new InvalidOperationException("Debes iniciar sesión para registrar una entrada");
        ValidarBodega(activo);

        const string consulta = """
            INSERT INTO Activos (
                Nombre, Color, TipoAdquisicion, FechaAdquisicion, Estado, IdBodega, TipoActivo,
                Modelo, NoSerie, Marca, EsFuncional, TipoEquipoRed, NoPuertosEthernet, Material, Alto, Largo, Ancho)
            OUTPUT INSERTED.IdActivo
            VALUES (
                @Nombre, @Color, @TipoAdquisicion, @FechaAdquisicion, @Estado, @IdBodega, @TipoActivo,
                @Modelo, @NoSerie, @Marca, @EsFuncional, @TipoEquipoRed, @NoPuertosEthernet, @Material, @Alto, @Largo, @Ancho);
            """;

        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlTransaction transaccion = conexion.BeginTransaction();
        try
        {
            await using SqlCommand comando = new(consulta, conexion, transaccion);
            AgregarParametrosActivo(comando, activo);
            activo.IdActivo = Convert.ToInt32(await comando.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false));

            const string movimiento = """
                INSERT INTO Movimientos (IdActivo, Tipo, Fecha, IdRegistradoPor, IdAutorizadoPor)
                VALUES (@IdActivo, 'Entrada', @Fecha, @IdRegistradoPor, NULL);
                """;
            await using SqlCommand comandoMovimiento = new(movimiento, conexion, transaccion);
            comandoMovimiento.Parameters.Add("@IdActivo", SqlDbType.Int).Value = activo.IdActivo;
            comandoMovimiento.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = DateTime.Now;
            comandoMovimiento.Parameters.Add("@IdRegistradoPor", SqlDbType.Int).Value = usuario.IdUsuario;
            await comandoMovimiento.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            await transaccion.CommitAsync(cancellationToken).ConfigureAwait(false);
            return activo.IdActivo;
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    public async Task ActualizarAsync(Activo activo, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(activo);
        ValidarBodega(activo);
        const string consulta = """
            UPDATE Activos SET
                Nombre = @Nombre, Color = @Color, TipoAdquisicion = @TipoAdquisicion,
                FechaAdquisicion = @FechaAdquisicion, Estado = @Estado, IdBodega = @IdBodega,
                TipoActivo = @TipoActivo, Modelo = @Modelo, NoSerie = @NoSerie, Marca = @Marca,
                EsFuncional = @EsFuncional, TipoEquipoRed = @TipoEquipoRed,
                NoPuertosEthernet = @NoPuertosEthernet, Material = @Material,
                Alto = @Alto, Largo = @Largo, Ancho = @Ancho
            WHERE IdActivo = @IdActivo;
            """;
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        AgregarParametrosActivo(comando, activo);
        comando.Parameters.Add("@IdActivo", SqlDbType.Int).Value = activo.IdActivo;
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        if (await comando.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false) == 0)
            throw new InvalidOperationException("El activo ya no existe");
    }

    public async Task EliminarAsync(int idActivo, CancellationToken cancellationToken = default)
    {
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlTransaction transaccion = conexion.BeginTransaction();
        try
        {
            const string consultaHistorial = """
                SELECT
                    (SELECT COUNT(*) FROM Movimientos WHERE IdActivo = @IdActivo AND Tipo <> 'Entrada') +
                    (SELECT COUNT(*) FROM Asignaciones WHERE IdActivo = @IdActivo) +
                    (SELECT COUNT(*) FROM SolicitudesActivos WHERE IdActivo = @IdActivo);
                """;
            await using SqlCommand historial = new(consultaHistorial, conexion, transaccion);
            historial.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            if (Convert.ToInt32(await historial.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false)) > 0)
                throw new InvalidOperationException("No se puede eliminar porque tiene historial. Registra una baja para conservar la auditoría");

            await using SqlCommand borrarEntrada = new(
                "DELETE FROM Movimientos WHERE IdActivo = @IdActivo AND Tipo = 'Entrada';", conexion, transaccion);
            borrarEntrada.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            await borrarEntrada.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

            await using SqlCommand comando = new("DELETE FROM Activos WHERE IdActivo = @IdActivo;", conexion, transaccion);
            comando.Parameters.Add("@IdActivo", SqlDbType.Int).Value = idActivo;
            if (await comando.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false) == 0)
                throw new InvalidOperationException("El activo ya no existe");
            await transaccion.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    private async Task<IReadOnlyList<Activo>> EjecutarConsultaAsync(string consulta, Action<SqlCommand> configurar, IProgress<int>? progreso = null, CancellationToken cancellationToken = default)
    {
        List<Activo> activos = new();
        progreso?.Report(10);
        await using SqlConnection conexion = _connectionFactory.CrearConexion();
        await using SqlCommand comando = new(consulta, conexion);
        configurar(comando);
        await conexion.OpenAsync(cancellationToken).ConfigureAwait(false);
        progreso?.Report(40);
        await using SqlDataReader lector = await comando.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await lector.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            cancellationToken.ThrowIfCancellationRequested();
            activos.Add(MapearActivo(lector));
            progreso?.Report(Math.Min(90, 40 + activos.Count * 5));
        }
        progreso?.Report(100);
        return activos;
    }

    private static Activo MapearActivo(SqlDataReader lector)
    {
        string tipo = lector.GetString(lector.GetOrdinal("TipoActivo"));
        Activo activo = tipo switch
        {
            "Electronico" => new Electronico(),
            "EquipoRed" => new EquipoRed(),
            "Oficina" => new ActivoOficina(),
            _ => throw new InvalidOperationException($"El tipo de activo '{tipo}' no está soportado")
        };

        activo.IdActivo = lector.GetInt32(lector.GetOrdinal("IdActivo"));
        activo.Nombre = lector.GetString(lector.GetOrdinal("Nombre"));
        activo.Color = TextoOpcional(lector, "Color");
        activo.TipoAdquisicion = Enum.Parse<TipoAdquisicion>(lector.GetString(lector.GetOrdinal("TipoAdquisicion")));
        activo.FechaDeAdquisicion = lector.GetDateTime(lector.GetOrdinal("FechaAdquisicion"));
        activo.Estado = Enum.Parse<EstadoActivo>(lector.GetString(lector.GetOrdinal("Estado")));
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
        return activo;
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
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 12).Value = activo.Estado.ToString();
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

    private static void ValidarBodega(Activo activo)
    {
        if (activo.BodegaActual is null || activo.BodegaActual.IdBodega <= 0)
            throw new ArgumentException("Selecciona una bodega para el activo", nameof(activo));
    }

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
}
