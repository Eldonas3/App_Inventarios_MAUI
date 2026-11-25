//Esta clase maneja la lógica de las Bodegas
//La necesito para construir Activo.cs
using Inventarios.Models.Enums;
namespace Inventarios.Models;

public class Bodega
{
    public int IdBodega {get; set;}
    public string Nombre {get; set;} = string.Empty;
    public TipoBodega Tipo {get; set;}

    public override string ToString()
    {
        return $"{Nombre} ({Tipo})";
    }
}