using System.Collections.ObjectModel;
using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services.Interfaces;

namespace Inventarios.ViewModels;

public sealed class AsignacionModalViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IActivoService _activoService;
    private readonly IMovimientoService _movimientoService;
    private readonly IAuthService _authService;
    private int _idActivo;
    private Activo? _activo;
    private Empleado? _empleadoSeleccionado;
    private string _mensajeError = string.Empty;

    public AsignacionModalViewModel(IActivoService activoService, IMovimientoService movimientoService, IAuthService authService)
    {
        _activoService = activoService;
        _movimientoService = movimientoService;
        _authService = authService;
        Title = "Asignación";
        EjecutarCommand = new Command(async () => await EjecutarAsync());
        CerrarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public ObservableCollection<Empleado> Empleados { get; } = new();
    public Command EjecutarCommand { get; }
    public Command CerrarCommand { get; }
    public Activo? Activo
    {
        get => _activo;
        private set
        {
            if (SetProperty(ref _activo, value))
            {
                OnPropertyChanged(nameof(EsRetiro));
                OnPropertyChanged(nameof(EsAsignacion));
                OnPropertyChanged(nameof(TextoOperacion));
                OnPropertyChanged(nameof(TextoBoton));
            }
        }
    }
    public Empleado? EmpleadoSeleccionado { get => _empleadoSeleccionado; set => SetProperty(ref _empleadoSeleccionado, value); }
    public bool EsRetiro => Activo?.Estado == EstadoActivo.Asignado;
    public bool EsAsignacion => !EsRetiro;
    public string TextoOperacion => EsRetiro ? "Cerrar la asignación y devolver el activo a disponibilidad" : "Selecciona al empleado que recibirá el activo";
    public string TextoBoton => EsRetiro ? "Confirmar retiro" : "Confirmar asignación";
    public string MensajeError { get => _mensajeError; private set => SetProperty(ref _mensajeError, value); }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idActivo", out object? valor) && int.TryParse(valor?.ToString(), out _idActivo))
            _ = CargarAsync();
    }

    private async Task CargarAsync()
    {
        IsBusy = true;
        try
        {
            Activo = await _activoService.ObtenerPorIdAsync(_idActivo);
            IReadOnlyList<Empleado> empleados = await _movimientoService.ObtenerEmpleadosAsync();
            ActualizarColeccion(Empleados, empleados);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeError = "No se pudo preparar la operación";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task EjecutarAsync()
    {
        if (Activo is null || _authService.UsuarioActual is not Usuario usuario) return;
        if (!EsRetiro && EmpleadoSeleccionado is null)
        {
            MensajeError = "Selecciona un empleado";
            return;
        }
        IsBusy = true;
        try
        {
            if (EsRetiro) await _movimientoService.RetirarAsync(_idActivo, usuario);
            else await _movimientoService.AsignarAsync(_idActivo, EmpleadoSeleccionado!.IdEmpleado, usuario);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            MensajeError = ex is InvalidOperationException ? ex.Message : "No se pudo completar la operación";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
