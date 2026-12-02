using Inventarios.Models.Enums;

namespace Inventarios.Models;

public class Solicitud
{
    public int IdSolicitud {get; set;}

    // el empleado que solicita un activo
    public Empleado? Solicitante {get; set;}
    //la lista de activos nuevos  que ingresan
    public  List<Activo> ActivosNuevos {get; set;} = new();
    //El estado poor defecto es pendiente
    public EstadoSolicitud Estado {get; set;} = EstadoSolicitud.Pendiente;
    public TipoSolicitud Tipo {get; set;} = TipoSolicitud.Ingreso;
    public DateTime FechaSolicitud {get; set;} = DateTime.Now;
    public string? Motivo {get; set;}
    public string? MotivoRechazo {get; set;}

    //Con  esta funcion realizamos una solicitud de ingreso de activos
    public void EnviarSolicitud()
    {
        //Nos aseguramos de que la lista de activos no este vacía
        if (ActivosNuevos.Count == 0)
        throw new InvalidOperationException("La  solicitud debe incluir al menos un activo");
        Estado = EstadoSolicitud.Pendiente;
    }

    //Cancelación de solicitud
    public void CancelarSolicitud()
    {   
        //Solo se pueden cancelar solicitus pendientes
        if (Estado != EstadoSolicitud.Pendiente)
        throw new InvalidOperationException("Solo se cancelan solicitudes pendientes");
        Estado =  EstadoSolicitud.Rechazada;
    }
}