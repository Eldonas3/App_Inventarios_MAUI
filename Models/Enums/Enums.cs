namespace Inventarios.Models.Enums;

//Error de  redacción menor corregido en EstadoActivo => Asiignado a Asignado
public enum EstadoActivo {Disponible, Baja, Asignado, Retirado}
public enum EstadoSolicitud {Pendiente, Autorizada, Rechazada}
public enum TipoSolicitud {Ingreso, Asignacion, Baja}
public enum TipoAdquisicion {Comprado, Rentado}
public enum TipoBodega {Activa, DeBajas}

public enum TipoMovimiento {Entrada, Asignacion, Retiro, Baja}
public enum RolUsuario {Jefe, Tecnico}