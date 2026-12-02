using System.Collections.ObjectModel;
using Inventarios.Models;
using Inventarios.Services.Interfaces;
using Inventarios.Views.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace Inventarios.ViewModels;

public sealed class MovimientosViewModel : BaseViewModel
{
    private readonly IMovimientoService _movimientoService;
    private readonly IAuthService _authService;
    private readonly IServiceProvider _services;
    private string _mensajeEstado = string.Empty;

    public MovimientosViewModel(IMovimientoService movimientoService, IAuthService authService, IServiceProvider services)
    {
        _movimientoService = movimientoService;
        _authService = authService;
        _services = services;
        Title = "Movimientos";
        CargarCommand = new Command(async () => await CargarAsync());
        CerrarSesionCommand = new Command(CerrarSesion);
    }

    public ObservableCollection<Movimiento> Movimientos { get; } = new();
    public Command CargarCommand { get; }
    public Command CerrarSesionCommand { get; }
    public string NombreUsuario => _authService.UsuarioActual is Empleado empleado ? $"{empleado.Nombre} {empleado.Apellidos}" : string.Empty;
    public string MensajeEstado { get => _mensajeEstado; private set => SetProperty(ref _mensajeEstado, value); }

    public async Task CargarAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            RolActual = _authService.UsuarioActual?.ObtenerRol() ?? string.Empty;
            OnPropertyChanged(nameof(NombreUsuario));
            IReadOnlyList<Movimiento> movimientos = await _movimientoService.ObtenerTodosAsync();
            ActualizarColeccion(Movimientos, movimientos);
            MensajeEstado = movimientos.Count == 0 ? "No hay movimientos registrados" : string.Empty;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeEstado = "No se pudo cargar la bitácora";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void CerrarSesion()
    {
        _authService.CerrarSesion();
        if (Application.Current?.Windows.FirstOrDefault() is Window ventana)
            ventana.Page = _services.GetRequiredService<LoginPage>();
    }
}
