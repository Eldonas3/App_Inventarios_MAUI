namespace Inventarios.Models.Interfaces;

// Punto de la rúbrica 3: contrato para los usuarios que autorizan solicitudes.
public interface IAutorizadorSolicitudes
{
    bool AutorizarEntrada(Solicitud solicitud);
    bool AutorizarBaja(Solicitud solicitud);
    void RechazarSolicitud(Solicitud solicitud, string motivo);
}
