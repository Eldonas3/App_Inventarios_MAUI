using Inventarios.Models.Enums;
namespace Inventarios.Models;

public class TecnicoInformatica : EmpleadoInformatica
{
    public void RegistrarEntrada(Activo activo, Bodega bodega)
    {
        activo.Estado = EstadoActivo.Disponible;
        activo.BodegaActual = bodega;
    }

    public void RegistrarRetiro(Activo activo)
    {
        activo.Estado = EstadoActivo.Retirado;
    }

    //Creamos una Solicituda para la baja
    public Solicitud SolicitarBaja(Activo activo, string  motivo) => new()
    {
        Solicitante = this,
        ActivosNuevos = new List<Activo> { activo},
        Estado  = EstadoSolicitud.Pendiente,
        FechaSolicitud = DateTime.Now
    };

    //Solicitamos un traslado a las bodegas bajas
    public void RegistrarTrasladoABodegaBajas(Activo activo, Bodega bodegaBajas)
    {
        activo.Estado = EstadoActivo.Baja;
        activo.BodegaActual = bodegaBajas;
    }

    public override string ObtenerRol()
    {
        return "Técnico de Informática";
    }
}