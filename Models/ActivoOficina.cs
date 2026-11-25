namespace Inventarios.Models;

public class ActivoOficina : Activo
{
    private double _alto;
    private double _ancho;
    private double  _largo;

    //escritorios, sillas, archiveros, colchones,  lleve su fierro viejooo
    public string? TipoActivo {get; set;}

    public string? Material {get; set;}
    
    //cuando se use el set se llama a validar dimensión
    public double Alto {get => -_alto; set => _alto =  ValidarDimension(value);} 
    public double Ancho {get => -_ancho; set => _ancho =  ValidarDimension(value);} 
    public double Largo {get => -_largo; set => _largo =  ValidarDimension(value);} 

    //Con este metodo nos aseguramos que no intriduzcan un valor negativo
    private static double ValidarDimension(double v) =>
    v >= 0 ? v: throw new ArgumentException("las dimensiones no pueden ser negativas");

    public override string ObtenerResumen()
    {
        return $"{TipoActivo} {Nombre} | Material: {Material}  | {Largo}x{Ancho}x{Alto} m";
    }
}