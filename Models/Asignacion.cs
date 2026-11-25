namespace Inventarios.Models;

public class Asignacion
{
    public int  IdAsignacion {get; set;}
    public Activo? Activo {get; set;}
    public Empleado? Empleado {get; set;}

    public DateTime FechaAsignacion {get; set;} =DateTime.Now;
    public DateTime? FechaRetiro {get; set;}
}