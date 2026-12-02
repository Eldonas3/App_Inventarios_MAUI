using Inventarios.Models.Enums;

namespace Inventarios.Models;

public abstract class Usuario
{
    private string _nombreUsuario =  string.Empty;

    public int IdUsuario {get; set;}

    //Validamos que el nombre de usuario no este vacio
    public string NombreUsuario
    {
        get => _nombreUsuario;
        set => _nombreUsuario =
        !string.IsNullOrWhiteSpace(value) ?
        value.Trim() :
        throw new ArgumentException("El nombre de usuario no puuede estar vacío");
    }

    public string PassWordHash {get; set;} = string.Empty;
    public bool Activo {get; set;} = true;
    //el set del estatus del login no debe ser accedido por todos
    public bool LoginStatus {get; protected set;}

    //La consulta a la BD la hace AuthService
    //Aqui soolo reflejamos el resultado de la consulta
    public bool IniciarSesion(string nombreUsuario, string passWordHash)
    {
        //Comparamos el nombre de usuario y la contraseña
        //Y eso lo asignamos al estatus
        LoginStatus = NombreUsuario == nombreUsuario && PassWordHash == passWordHash;
        return LoginStatus;
    }

    //solo adignamos false para cerrar la sesión
    public void CerrarSesion() => LoginStatus = false;

    //Punto 4: Polimorfismo en Usuario
    public abstract string ObtenerRol();
}