using Inventarios.Models;
using Inventarios.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventarios.ViewModels;

public sealed class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private string _nombreUsuario = string.Empty;
    private string _contrasena = string.Empty;
    private string _mensajeError = string.Empty;
    private bool _tieneError;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        Title = "Inicio de sesión";
        IniciarSesionCommand = new Command(async () => await IniciarSesionAsync(), PuedeIniciarSesion);
    }

    public event EventHandler? SesionIniciada;

    public Command IniciarSesionCommand { get; }

    public string NombreUsuario
    {
        get => _nombreUsuario;
        set
        {
            if (SetProperty(ref _nombreUsuario, value))
                IniciarSesionCommand.ChangeCanExecute();
        }
    }

    public string Contrasena
    {
        get => _contrasena;
        set
        {
            if (SetProperty(ref _contrasena, value))
                IniciarSesionCommand.ChangeCanExecute();
        }
    }

    public string MensajeError
    {
        get => _mensajeError;
        private set => SetProperty(ref _mensajeError, value);
    }

    public bool TieneError
    {
        get => _tieneError;
        private set => SetProperty(ref _tieneError, value);
    }

    protected override void OnIsBusyChanged() => IniciarSesionCommand.ChangeCanExecute();

    private bool PuedeIniciarSesion() =>
        !IsBusy && !string.IsNullOrWhiteSpace(NombreUsuario) && !string.IsNullOrEmpty(Contrasena);

    private async Task IniciarSesionAsync()
    {
        if (!PuedeIniciarSesion()) return;

        IsBusy = true;
        TieneError = false;
        MensajeError = string.Empty;

        try
        {
            Usuario? usuario = await _authService.IniciarSesionAsync(NombreUsuario, Contrasena);
            if (usuario is null)
            {
                MensajeError = "Usuario o contraseña incorrectos, o el usuario está inactivo";
                TieneError = true;
                return;
            }

            RolActual = usuario.ObtenerRol();
            SesionIniciada?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeError = "No se pudo conectar con SQL Server. Revisa la configuración de conexión";
            TieneError = true;
        }
        finally
        {
            Contrasena = string.Empty;
            IsBusy = false;
        }
    }
}
