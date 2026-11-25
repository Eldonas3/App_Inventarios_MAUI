namespace Inventarios.Models;

public class EmpleadoInformatica : Empleado
{
    public string Puesto {get; set;} = string.Empty;

    //El empleado de informatica sea jefe o tecnico puede actualizar
    //un activo
    public void  ActualizarActivo(Activo activo)
    {
        //valida y persiste vía servicio
    }

    public override string ObtenerRol()
    {
        return "Empleado de Informatica";
    }
}