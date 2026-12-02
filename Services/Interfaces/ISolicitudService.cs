using Inventarios.Models;

namespace Inventarios.Services.Interfaces;

public interface ISolicitudService
{
    Task<IReadOnlyList<Solicitud>> ObtenerTodasAsync(CancellationToken cancellationToken = default);
    Task<int> CrearAsync(Solicitud solicitud, CancellationToken cancellationToken = default);
    Task AutorizarAsync(int idSolicitud, JefeInformatica jefe, CancellationToken cancellationToken = default);
    Task RechazarAsync(int idSolicitud, JefeInformatica jefe, string motivo, CancellationToken cancellationToken = default);
}
