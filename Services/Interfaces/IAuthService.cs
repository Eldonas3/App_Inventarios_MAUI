using Inventarios.Models;

namespace Inventarios.Services.Interfaces;

public interface IAuthService
{
    Usuario? UsuarioActual { get; }
    Task<Usuario?> IniciarSesionAsync(string nombreUsuario, string contrasena, CancellationToken cancellationToken = default);
    void CerrarSesion();
}
