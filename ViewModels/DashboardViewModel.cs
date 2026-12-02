using Inventarios.Models;
using Inventarios.Services.Interfaces;

namespace Inventarios.ViewModels;

public sealed class DashboardViewModel : BaseViewModel
{
    private readonly IActivoService _activoService;
    private readonly ISolicitudService _solicitudService;
    private readonly IAuthService _authService;
    private int _disponibles;
    private int _asignados;
    private int _bajas;
    private int _solicitudesPendientes;

    public DashboardViewModel(IActivoService activoService, ISolicitudService solicitudService, IAuthService authService)
    {
        _activoService = activoService;
        _solicitudService = solicitudService;
        _authService = authService;
        Title = "Inicio";
        CargarCommand = new Command(async () => await CargarAsync());
        AbrirActivosCommand = new Command(async () => await Shell.Current.GoToAsync("//ActivosPage"));
        AbrirSolicitudesCommand = new Command(async () => await Shell.Current.GoToAsync("//SolicitudesPage"));
    }

    public Command CargarCommand { get; }
    public Command AbrirActivosCommand { get; }
    public Command AbrirSolicitudesCommand { get; }
    public int Disponibles { get => _disponibles; private set => SetProperty(ref _disponibles, value); }
    public int Asignados { get => _asignados; private set => SetProperty(ref _asignados, value); }
    public int Bajas { get => _bajas; private set => SetProperty(ref _bajas, value); }
    public int SolicitudesPendientes { get => _solicitudesPendientes; private set => SetProperty(ref _solicitudesPendientes, value); }
    public string NombreUsuario => _authService.UsuarioActual is Empleado empleado ? $"{empleado.Nombre} {empleado.Apellidos}" : string.Empty;
    public bool EsJefe => _authService.UsuarioActual is JefeInformatica;

    public async Task CargarAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            RolActual = _authService.UsuarioActual?.ObtenerRol() ?? string.Empty;
            OnPropertyChanged(nameof(NombreUsuario));
            OnPropertyChanged(nameof(EsJefe));
            Task<IReadOnlyList<Activo>> tareaActivos = _activoService.ObtenerTodosAsync();
            Task<IReadOnlyList<Solicitud>> tareaSolicitudes = _solicitudService.ObtenerTodasAsync();
            await Task.WhenAll(tareaActivos, tareaSolicitudes);
            IReadOnlyList<Activo> activos = await tareaActivos;
            Disponibles = activos.Count(a => a.Estado == Models.Enums.EstadoActivo.Disponible);
            Asignados = activos.Count(a => a.Estado == Models.Enums.EstadoActivo.Asignado);
            Bajas = activos.Count(a => a.Estado == Models.Enums.EstadoActivo.Baja);
            SolicitudesPendientes = (await tareaSolicitudes).Count(s => s.Estado == Models.Enums.EstadoSolicitud.Pendiente);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await MostrarErrorAsync("No se pudo cargar el resumen del inventario");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static Task MostrarErrorAsync(string mensaje) =>
        Application.Current?.Windows.FirstOrDefault()?.Page?.DisplayAlertAsync("Inventarios", mensaje, "Aceptar") ?? Task.CompletedTask;
}
