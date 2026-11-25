namespace Inventarios.Models;

public class Empleado : Usuario
{
    public int IdEmpleado {get; set;}

    public  string Nombre {get;  set;} = string.Empty;
    public string Apellidos {get;  set;} = string.Empty;
    public string Departamento {get;  set;} = string.Empty;

    public override string ObtenerRol()
    {
        return "Empleado";
    }

    public override string ToString()
    {
        return $"{Nombre} {Apellidos} - {Departamento}";
    }
}