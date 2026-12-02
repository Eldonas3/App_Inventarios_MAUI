using Inventarios.Models.Enums;
using Inventarios.Models.Interfaces;

namespace Inventarios.Models;

public class TecnicoInformatica : EmpleadoInformatica, IGestorActivos
{
    public void RegistrarEntrada(Activo activo, Bodega bodega)
    {
        ArgumentNullException.ThrowIfNull(activo);
        ArgumentNullException.ThrowIfNull(bodega);
        if (bodega.Tipo != TipoBodega.Activa)
            throw new ArgumentException("Las entradas deben registrarse en una bodega activa", nameof(bodega));

        activo.Estado = EstadoActivo.Disponible;
        activo.BodegaActual = bodega;
    }

    public void RegistrarRetiro(Activo activo)
    {
        ArgumentNullException.ThrowIfNull(activo);
        activo.Estado = EstadoActivo.Disponible;
    }

    public Solicitud SolicitarBaja(Activo activo, string motivo)
    {
        ArgumentNullException.ThrowIfNull(activo);
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("El motivo de la baja no puede estar vacío", nameof(motivo));

        Solicitud solicitud = new()
        {
            Solicitante = this,
            ActivosNuevos = new List<Activo> { activo },
            Estado = EstadoSolicitud.Pendiente,
            Tipo = TipoSolicitud.Baja,
            Motivo = motivo.Trim(),
            FechaSolicitud = DateTime.Now
        };
        solicitud.EnviarSolicitud();
        return solicitud;
    }

    public void RegistrarTrasladoABodegaBajas(Activo activo, Bodega bodegaBajas)
    {
        ArgumentNullException.ThrowIfNull(activo);
        ArgumentNullException.ThrowIfNull(bodegaBajas);
        if (bodegaBajas.Tipo != TipoBodega.DeBajas)
            throw new ArgumentException("El destino debe ser una bodega de bajas", nameof(bodegaBajas));

        activo.Estado = EstadoActivo.Baja;
        activo.BodegaActual = bodegaBajas;
    }

    public override string ObtenerRol()
    {
        return "Técnico de Informática";
    }
}