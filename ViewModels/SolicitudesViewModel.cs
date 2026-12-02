using System.Collections.ObjectModel;
using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services;
using Inventarios.Services.Interfaces;

namespace Inventarios.ViewModels;

public sealed class SolicitudesViewModel : BaseViewModel
{
    private readonly ISolicitudService _solicitudService;
    private readonly IAuthService _authService;
    private readonly ColeccionSegura<Solicitud> _origen = new();
    private int _pendientes;
    private string _mensajeEstado = string.Empty;

    public SolicitudesViewModel(ISolicitudService solicitudService, IAuthService authService)
    {
        _solicitudService = solicitudService;
        _authService = authService;
        Title = "Solicitudes";
        CargarCommand = new Command(async () => await CargarAsync());
        NuevaSolicitudCommand = new Command(async () => await Shell.Current.GoToAsync("SolicitudFormPage"));
        AutorizarCommand = new Command<Solicitud>(async solicitud => await AutorizarAsync(solicitud));
        RechazarCommand = new Command<Solicitud>(async solicitud => await RechazarAsync(solicitud));
    }

    public ObservableCollection<Solicitud> Solicitudes { get; } = new();
    public Command CargarCommand { get; }
    public Command NuevaSolicitudCommand { get; }
    public Command<Solicitud> AutorizarCommand { get; }
    public Command<Solicitud> RechazarCommand { get; }
    public bool EsJefe => _authService.UsuarioActual is JefeInformatica;
    public int Pendientes { get => _pendientes; private set => SetProperty(ref _pendientes, value); }
    public string MensajeEstado { get => _mensajeEstado; private set => SetProperty(ref _mensajeEstado, value); }

    public async Task CargarAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            OnPropertyChanged(nameof(EsJefe));
            IReadOnlyList<Solicitud> solicitudes = await _solicitudService.ObtenerTodasAsync();
            _origen.Reemplazar(solicitudes);
            Pendientes = _origen.Proyectar(s => s.Estado).Count(e => e == EstadoSolicitud.Pendiente);
            ActualizarColeccion(Solicitudes, solicitudes);
            MensajeEstado = solicitudes.Count == 0 ? "No hay solicitudes registradas" : string.Empty;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeEstado = "No se pudieron cargar las solicitudes";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task AutorizarAsync(Solicitud? solicitud)
    {
        if (solicitud is null || _authService.UsuarioActual is not JefeInformatica jefe) return;
        try
        {
            await _solicitudService.AutorizarAsync(solicitud.IdSolicitud, jefe);
            await CargarAsync();
        }
        catch (Exception ex)
        {
            await MostrarErrorAsync(ex is InvalidOperationException ? ex.Message : "No se pudo autorizar la solicitud");
        }
    }

    private async Task RechazarAsync(Solicitud? solicitud)
    {
        if (solicitud is null || _authService.UsuarioActual is not JefeInformatica jefe) return;
        Page? pagina = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (pagina is null) return;
        string? motivo = await pagina.DisplayPromptAsync("Rechazar solicitud", "Escribe el motivo", "Rechazar", "Cancelar");
        if (string.IsNullOrWhiteSpace(motivo)) return;
        try
        {
            await _solicitudService.RechazarAsync(solicitud.IdSolicitud, jefe, motivo);
            await CargarAsync();
        }
        catch (Exception ex)
        {
            await MostrarErrorAsync(ex is InvalidOperationException ? ex.Message : "No se pudo rechazar la solicitud");
        }
    }

    private static Task MostrarErrorAsync(string mensaje) =>
        Application.Current?.Windows.FirstOrDefault()?.Page?.DisplayAlertAsync("Solicitudes", mensaje, "Aceptar") ?? Task.CompletedTask;
}
