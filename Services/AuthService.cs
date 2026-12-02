using System.Security.Cryptography;
using System.Text;
using Inventarios.Models;
using Inventarios.Services.Interfaces;

namespace Inventarios.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public AuthService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository ?? throw new ArgumentNullException(nameof(usuarioRepository));
    }

    public Usuario? UsuarioActual { get; private set; }

    public async Task<Usuario?> IniciarSesionAsync(string nombreUsuario, string contrasena, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new ArgumentException("El nombre de usuario no puede estar vacío", nameof(nombreUsuario));
        if (string.IsNullOrEmpty(contrasena))
            throw new ArgumentException("La contraseña no puede estar vacía", nameof(contrasena));

        string nombreNormalizado = nombreUsuario.Trim();
        Usuario? usuario = await _usuarioRepository
            .ObtenerPorNombreUsuarioAsync(nombreNormalizado, cancellationToken)
            .ConfigureAwait(false);

        if (usuario is null || !usuario.Activo)
        {
            UsuarioActual = null;
            return null;
        }

        string contrasenaHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(contrasena))).ToLowerInvariant();
        if (!usuario.IniciarSesion(nombreNormalizado, contrasenaHash))
        {
            UsuarioActual = null;
            return null;
        }

        UsuarioActual = usuario;
        return usuario;
    }

    public void CerrarSesion()
    {
        UsuarioActual?.CerrarSesion();
        UsuarioActual = null;
    }
}
