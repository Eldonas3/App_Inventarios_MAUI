// Un activo es todo objeto electronico o mueble que se use en la oficina
//Clase abstracta 1, con ncappsulamiento y polimorfismo

using Inventarios.Models.Enums;
namespace Inventarios.Models;

public abstract class Activo
{
    private string _nombre = string.Empty;
    public int IdActivo {get; set;}

    //agregamos una excepcion para evitar que dejen el
    //nombre del activo vacío
    public string Nombre
    {
        get => _nombre;
        //nota: Trim  modifica el string para quitar lo que estorbe
        set => _nombre =  !string.IsNullOrWhiteSpace(value)?value.Trim():throw new ArgumentException("El nombre del activo no puede estar vacío");
    }

    public string? Color {get; set;}
    //Hacemos uso de los enums
    public TipoAdquisicion TipoAdquisicion {get; set;}
    //Usamos un tipo de dato acorde a la fecha, cuando use la bd quiero guardar las fechas como datetime
    public DateTime FechaDeAdquisicion {get; set;}
    //El estado por defecto es disponible
    public EstadoActivo Estado {get; set;} = EstadoActivo.Disponible;
    //Con esto sabemos en que bodega esta el activo
    public Bodega? BodegaActual {get;  set;}

    //Punto de la rubrica 4: método abstracto, cada clase derivada lo implementa
    //Se obtendrá un resumen del activo enn cuestión
    public abstract string ObtenerResumen();

    //Punto 4: virtual, en este método se calcula la depreciación del activo
    //cada clase derivada lo puede ajustar
    public virtual decimal CalcularDepreciacion()
    {
        //Se toma la fecha de hoy y aprovechando que la fecha de adquisicion es DateTime
        //se resta, se trransforma a días y se divide por los días del año
        double anios = (DateTime.Today - FechaDeAdquisicion).Days / 365.0;
        //regresamos el valor restante con una depreciación del 10% anual
        return Math.Max(0m, 1m - (decimal)anios * 0.10m);
    }

    public override string ToString()
    {
        return $"{IdActivo} - {Nombre} ({Estado})";
    }

}