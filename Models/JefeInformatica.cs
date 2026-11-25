using Inventarios.Models.Enums;
namespace Inventarios.Models;

public class JefeInformatica : EmpleadoInformatica
{
    public bool AutorizarEntrada(Solicitud solicitud) => Autorizar(solicitud);

    public bool AutorizarBaja(Solicitud solicitud) => Autorizar(solicitud);

    //El jefe de info autoriza o rechaza las solicitudes
    private bool Autorizar(Solicitud solicitud)
    {
        // si la solicitud no esta pendiente se rechaza
        if (solicitud.Estado != EstadoSolicitud.Pendiente) return  false;
        solicitud.Estado = EstadoSolicitud.Autorizada;
        return true;
    }

    public void RechazarSolicitud(Solicitud solicitud, string motivo)
    {
        solicitud.Estado = EstadoSolicitud.Rechazada;
        solicitud.MotivoRechazo = motivo;
    }

    public override string ObtenerRol()
    {
        return "Jefe de innformática";
    }
}