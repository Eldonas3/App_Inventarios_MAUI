using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace Inventarios.ViewModels;

public sealed class ActivoDetalleViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IActivoService _activoService;
    private readonly IMovimientoService _movimientoService;
    private readonly IAuthService _authService;
    private int _idActivo;
    private Activo? _activo;

    public ActivoDetalleViewModel(IActivoService activoService, IMovimientoService movimientoService, IAuthService authService)
    {
        _activoService = activoService;
        _movimientoService = movimientoService;
        _authService = authService;
        Title = "Detalle del activo";
        CargarCommand = new Command(async () => await CargarAsync());
        EditarCommand = new Command(async () => await Shell.Current.GoToAsync("ActivoFormPage", new Dictionary<string, object> { ["idActivo"] = _idActivo }));
        AsignarRetirarCommand = new Command(async () => await Shell.Current.GoToAsync("AsignacionBottomSheet", new Dictionary<string, object> { ["idActivo"] = _idActivo }));
        EliminarCommand = new Command(async () => await EliminarAsync());
        DarBajaCommand = new Command(async () => await DarBajaAsync());
        VolverCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public Command CargarCommand { get; }
    public Command EditarCommand { get; }
    public Command AsignarRetirarCommand { get; }
    public Command EliminarCommand { get; }
    public Command DarBajaCommand { get; }
    public Command VolverCommand { get; }
    public Activo? Activo
    {
        get => _activo;
        private set
        {
            if (SetProperty(ref _activo, value))
            {
                OnPropertyChanged(nameof(TieneActivo));
                OnPropertyChanged(nameof(EsElectronico));
                OnPropertyChanged(nameof(EsEquipoRed));
                OnPropertyChanged(nameof(EsOficina));
                OnPropertyChanged(nameof(Electronico));
                OnPropertyChanged(nameof(EquipoRed));
                OnPropertyChanged(nameof(Oficina));
                OnPropertyChanged(nameof(TextoAsignarRetirar));
                OnPropertyChanged(nameof(PuedeEliminar));
                OnPropertyChanged(nameof(PuedeAsignarRetirar));
                OnPropertyChanged(nameof(PuedeDarBaja));
                OnPropertyChanged(nameof(Resumen));
                OnPropertyChanged(nameof(Depreciacion));
            }
        }
    }
    public bool TieneActivo => Activo is not null;
    public bool EsElectronico => Activo is Electronico;
    public bool EsEquipoRed => Activo is EquipoRed;
    public bool EsOficina => Activo is ActivoOficina;
    public Electronico? Electronico => Activo as Electronico;
    public EquipoRed? EquipoRed => Activo as EquipoRed;
    public ActivoOficina? Oficina => Activo as ActivoOficina;
    public bool PuedeEliminar => Activo is not null;
    public bool PuedeAsignarRetirar => Activo?.Estado is EstadoActivo.Disponible or EstadoActivo.Asignado;
    public bool PuedeDarBaja => Activo is not null && Activo.Estado != EstadoActivo.Baja;
    public string Resumen => Activo?.ObtenerResumen() ?? string.Empty;
    public decimal Depreciacion => Activo?.CalcularDepreciacion() ?? 0;
    public string TextoAsignarRetirar => Activo?.Estado == EstadoActivo.Asignado ? "Retirar asignación" : "Asignar activo";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idActivo", out object? valor) && int.TryParse(valor?.ToString(), out _idActivo))
            _ = CargarAsync();
    }

    public async Task CargarAsync()
    {
        if (IsBusy || _idActivo <= 0) return;
        IsBusy = true;
        try
        {
            Activo = await _activoService.ObtenerPorIdAsync(_idActivo);
            if (Activo is null) await MostrarErrorAsync("El activo ya no existe");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await MostrarErrorAsync("No se pudo cargar el detalle");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task EliminarAsync()
    {
        if (Activo is null || !await ConfirmarAsync("Eliminar activo", "Esta acción elimina el registro. Si tiene historial, utiliza Dar de baja.")) return;
        try
        {
            await _activoService.EliminarAsync(_idActivo);
            await Shell.Current.GoToAsync("..");
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            await MostrarErrorAsync("No se puede eliminar porque tiene movimientos o asignaciones. Registra una baja para conservar la auditoría");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await MostrarErrorAsync("No se pudo eliminar el activo");
        }
    }

    private async Task DarBajaAsync()
    {
        if (Activo is null || _authService.UsuarioActual is not Usuario usuario ||
            !await ConfirmarAsync("Dar de baja", "El activo se trasladará a la bodega de bajas")) return;
        try
        {
            await _movimientoService.DarBajaAsync(_idActivo, usuario);
            await CargarAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await MostrarErrorAsync("No se pudo registrar la baja");
        }
    }

    private static Task<bool> ConfirmarAsync(string titulo, string mensaje) =>
        Application.Current?.Windows.FirstOrDefault()?.Page?.DisplayAlertAsync(titulo, mensaje, "Confirmar", "Cancelar") ?? Task.FromResult(false);

    private static Task MostrarErrorAsync(string mensaje) =>
        Application.Current?.Windows.FirstOrDefault()?.Page?.DisplayAlertAsync("Activos", mensaje, "Aceptar") ?? Task.CompletedTask;
}
