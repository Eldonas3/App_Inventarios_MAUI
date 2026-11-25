namespace Inventarios.Models;

public class EquipoRed : Electronico
{
    private int _noPuertosEthernet;
    //Switch, Router, AP, etc...
    public string? TipoEquipoRed { get; set;}

    //Todos los equipos de red deben teber al menos 1 puerto ethernet
    //Si no, lanzamos execpción
    public int NoPuertosEthernet
    {
        get => _noPuertosEthernet;
        set => _noPuertosEthernet = value > 0 ? value : throw new ArgumentException("El equipo debe tener al menos un puerto");
    }

    public override string ObtenerResumen()
    {
        return $"{TipoEquipoRed} {Marca} {Modelo} {Color} | Puertos: {NoPuertosEthernet} | Serie:  {NoSerie}";
    }
}