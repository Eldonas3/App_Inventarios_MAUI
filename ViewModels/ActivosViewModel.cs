using System.Collections.ObjectModel;
using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services;
using Inventarios.Services.Interfaces;

namespace Inventarios.ViewModels;

public sealed class ActivosViewModel : BaseViewModel
{
    private readonly IActivoService _activoService;
    private readonly ColeccionSegura<Activo> _origen = new();
    private CancellationTokenSource? _cancelacion;
    private string _textoBusqueda = string.Empty;
    private string _tipoSeleccionado = "Todos";
    private string _estadoSeleccionado = "Todos";
    private double _progreso;
    private string _mensajeEstado = string.Empty;
    private int _totalGeneral;

    public ActivosViewModel(IActivoService activoService)
    {
        _activoService = activoService;
        Title = "Activos";
        CargarCommand = new Command(async () => await CargarAsync());
        CancelarCargaCommand = new Command(() => _cancelacion?.Cancel());
        BuscarCommand = new Command(AplicarFiltros);
        NuevoActivoCommand = new Command(async () => await Shell.Current.GoToAsync("ActivoFormPage"));
        VerDetalleCommand = new Command<Activo>(async activo =>
        {
            if (activo is not null)
                await Shell.Current.GoToAsync("ActivoDetallePage", new Dictionary<string, object> { ["idActivo"] = activo.IdActivo });
        });
        EscanearCommand = new Command(() => MensajeEstado = "En Windows captura el número de serie en la búsqueda; el escáner se habilitará para Android");
    }

    public ObservableCollection<Activo> Activos { get; } = new();
    public IReadOnlyList<string> Tipos { get; } = new[] { "Todos", "Electronico", "EquipoRed", "Oficina" };
    public IReadOnlyList<string> Estados { get; } = new[] { "Todos", "Disponible", "Asignado", "Retirado", "Baja" };
    public Command CargarCommand { get; }
    public Command CancelarCargaCommand { get; }
    public Command BuscarCommand { get; }
    public Command NuevoActivoCommand { get; }
    public Command<Activo> VerDetalleCommand { get; }
    public Command EscanearCommand { get; }

    public string TextoBusqueda { get => _textoBusqueda; set => SetProperty(ref _textoBusqueda, value); }
    public string TipoSeleccionado
    {
        get => _tipoSeleccionado;
        set { if (SetProperty(ref _tipoSeleccionado, value)) AplicarFiltros(); }
    }
    public string EstadoSeleccionado
    {
        get => _estadoSeleccionado;
        set { if (SetProperty(ref _estadoSeleccionado, value)) AplicarFiltros(); }
    }
    public double Progreso { get => _progreso; private set => SetProperty(ref _progreso, value); }
    public string MensajeEstado { get => _mensajeEstado; private set => SetProperty(ref _mensajeEstado, value); }
    public int TotalGeneral { get => _totalGeneral; private set => SetProperty(ref _totalGeneral, value); }

    public async Task CargarAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        Progreso = 0;
        MensajeEstado = string.Empty;
        _cancelacion = new CancellationTokenSource();
        Progress<int> progreso = new(valor => Progreso = valor / 100d);
        try
        {
            IReadOnlyList<Activo> activos = await _activoService.ObtenerTodosAsync(
                progreso: progreso, cancellationToken: _cancelacion.Token);
            _origen.Reemplazar(activos);
            TotalGeneral = _origen.Proyectar(a => a.IdActivo).Count;
            AplicarFiltros();
        }
        catch (OperationCanceledException)
        {
            MensajeEstado = "Carga cancelada";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeEstado = "No se pudieron cargar los activos";
        }
        finally
        {
            _cancelacion.Dispose();
            _cancelacion = null;
            IsBusy = false;
        }
    }

    private void AplicarFiltros()
    {
        IEnumerable<Activo> consulta = _origen.ObtenerCopia();
        if (!string.IsNullOrWhiteSpace(TextoBusqueda))
        {
            string texto = TextoBusqueda.Trim();
            consulta = consulta.Where(a =>
                a.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                (a as Electronico)?.NoSerie?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
                (a as Electronico)?.Marca?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true);
        }
        if (TipoSeleccionado != "Todos")
            consulta = consulta.Where(a => ObtenerTipo(a) == TipoSeleccionado);
        if (EstadoSeleccionado != "Todos")
            consulta = consulta.Where(a => a.Estado.ToString() == EstadoSeleccionado);
        ActualizarColeccion(Activos, consulta.ToList());
    }

    private static string ObtenerTipo(Activo activo) => activo switch
    {
        EquipoRed => "EquipoRed",
        Electronico => "Electronico",
        ActivoOficina => "Oficina",
        _ => string.Empty
    };

    protected override void OnIsBusyChanged()
    {
        CargarCommand.ChangeCanExecute();
        CancelarCargaCommand.ChangeCanExecute();
    }
}
