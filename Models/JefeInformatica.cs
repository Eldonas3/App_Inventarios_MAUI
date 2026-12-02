using Inventarios.Models.Enums;
using Inventarios.Models.Interfaces;

namespace Inventarios.Models;

public class JefeInformatica : EmpleadoInformatica, IAutorizadorSolicitudes
{
    public bool AutorizarEntrada(Solicitud solicitud) => Autorizar(solicitud);

    public bool AutorizarBaja(Solicitud solicitud) => Autorizar(solicitud);

    private static bool Autorizar(Solicitud solicitud)
    {
        ArgumentNullException.ThrowIfNull(solicitud);
        if (solicitud.Estado != EstadoSolicitud.Pendiente) return false;

        solicitud.Estado = EstadoSolicitud.Autorizada;
        solicitud.MotivoRechazo = null;
        return true;
    }

    public void RechazarSolicitud(Solicitud solicitud, string motivo)
    {
        ArgumentNullException.ThrowIfNull(solicitud);
        if (solicitud.Estado != EstadoSolicitud.Pendiente)
            throw new InvalidOperationException("Solo se pueden rechazar solicitudes pendientes");
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("El motivo de rechazo no puede estar vacío", nameof(motivo));

        solicitud.Estado = EstadoSolicitud.Rechazada;
        solicitud.MotivoRechazo = motivo.Trim();
    }

    public override string ObtenerRol()
    {
        return "Jefe de Informática";
    }
}