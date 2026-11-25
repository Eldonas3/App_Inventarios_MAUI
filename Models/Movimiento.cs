using Inventarios.Models.Enums;
namespace  Inventarios.Models;

public class Movimiento
{
    public int IdMovimiento {get; set;}
    public Activo? Activo {get; set;}
    public TipoMovimiento Tipo {get; set;}
    public DateTime Fecha {get; set;} = DateTime.Now;
    public Usuario? RegistradooPor {get; set;}
    public Usuario? AutorizadoPor {get; set;}
}