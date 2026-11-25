namespace Inventarios.Models;

// Electronico tambien es un activo
public class Electronico : Activo
{
    public string? Modelo {get; set;}
    public string? NoSerie {get; set;}
    public string? Marca {get; set;}

    public bool EsFuncional {get; set;}

    public override string ObtenerResumen()
    {   
        //aqui se muestra la herencia de Activo
        return $"{Nombre} {Marca} {Modelo} {Color} | Serie {NoSerie} | Funcional: {(EsFuncional ? "Si":"No")}";
    }

    //Sobrescribimos el metodo para calcular la depreciación de un activo
    public override decimal CalcularDepreciacion()
    {
        //misma formula que en activos
        double anios = (DateTime.Today - FechaDeAdquisicion).Days /  365.0;
        //pero aquí retornamos una depreciacion del 20% anual
        return Math.Max(0m, 1m - (decimal)anios * 0.20m);
    }
}