namespace Inventarios.Models.Enums;

public enum EstadoActivo {Disponible, Baja, Asiignado, Retirado}
public enum EstadoSolicitud {Pendiente, Autorizada, Rechazada}
public enum TipoAdquisicion {Comprado, Rentado}
public enum TipoBodega {Activa, DeBajas}

public enum TipoMovimiento {Entrada, Asignacion, Retiro, Baja}
public enum RolUsuario {Jefe, Tecnico}