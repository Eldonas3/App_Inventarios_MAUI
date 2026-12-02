using Inventarios.Models;
using Inventarios.Models.Enums;

namespace Inventarios.Services.Interfaces;

public interface IActivoService
{
    Task<IReadOnlyList<Activo>> ObtenerTodosAsync(string? texto = null, EstadoActivo? estado = null, string? tipo = null, IProgress<int>? progreso = null, CancellationToken cancellationToken = default);
    Task<Activo?> ObtenerPorIdAsync(int idActivo, CancellationToken cancellationToken = default);
    Task<Activo?> ObtenerPorNoSerieAsync(string noSerie, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Bodega>> ObtenerBodegasAsync(CancellationToken cancellationToken = default);
    Task<int> CrearAsync(Activo activo, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Activo activo, CancellationToken cancellationToken = default);
    Task EliminarAsync(int idActivo, CancellationToken cancellationToken = default);
}
