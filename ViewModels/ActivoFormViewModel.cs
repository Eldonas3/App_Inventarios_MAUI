using System.Collections.ObjectModel;
using System.Globalization;
using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services.Interfaces;

namespace Inventarios.ViewModels;

public sealed class ActivoFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IActivoService _activoService;
    private int _idActivo;
    private string _tipoSeleccionado = "Electronico";
    private Bodega? _bodegaSeleccionada;
    private string _nombre = string.Empty;
    private string _color = string.Empty;
    private string _tipoAdquisicion = "Comprado";
    private string _estadoSeleccionado = "Disponible";
    private DateTime _fechaAdquisicion = DateTime.Today;
    private string _modelo = string.Empty;
    private string _noSerie = string.Empty;
    private string _marca = string.Empty;
    private bool _esFuncional = true;
    private string _tipoEquipoRed = string.Empty;
    private string _noPuertosEthernet = "1";
    private string _material = string.Empty;
    private string _alto = "0";
    private string _largo = "0";
    private string _ancho = "0";
    private string _mensajeError = string.Empty;

    public ActivoFormViewModel(IActivoService activoService)
    {
        _activoService = activoService;
        Title = "Nuevo activo";
        GuardarCommand = new Command(async () => await GuardarAsync());
        CancelarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public ObservableCollection<Bodega> Bodegas { get; } = new();
    public IReadOnlyList<string> Tipos { get; } = new[] { "Electronico", "EquipoRed", "Oficina" };
    public IReadOnlyList<string> TiposAdquisicion { get; } = new[] { "Comprado", "Rentado" };
    public IReadOnlyList<string> Estados { get; } = new[] { "Disponible", "Asignado", "Retirado", "Baja" };
    public Command GuardarCommand { get; }
    public Command CancelarCommand { get; }
    public bool EsNuevo => _idActivo == 0;
    public string TextoBoton => EsNuevo ? "Registrar entrada" : "Guardar cambios";
    public bool EsElectronico => TipoSeleccionado is "Electronico" or "EquipoRed";
    public bool EsEquipoRed => TipoSeleccionado == "EquipoRed";
    public bool EsOficina => TipoSeleccionado == "Oficina";

    public string TipoSeleccionado
    {
        get => _tipoSeleccionado;
        set
        {
            if (!SetProperty(ref _tipoSeleccionado, value)) return;
            OnPropertyChanged(nameof(EsElectronico));
            OnPropertyChanged(nameof(EsEquipoRed));
            OnPropertyChanged(nameof(EsOficina));
        }
    }
    public Bodega? BodegaSeleccionada { get => _bodegaSeleccionada; set => SetProperty(ref _bodegaSeleccionada, value); }
    public string Nombre { get => _nombre; set => SetProperty(ref _nombre, value); }
    public string Color { get => _color; set => SetProperty(ref _color, value); }
    public string TipoAdquisicion { get => _tipoAdquisicion; set => SetProperty(ref _tipoAdquisicion, value); }
    public string EstadoSeleccionado { get => _estadoSeleccionado; set => SetProperty(ref _estadoSeleccionado, value); }
    public DateTime FechaAdquisicion { get => _fechaAdquisicion; set => SetProperty(ref _fechaAdquisicion, value); }
    public string Modelo { get => _modelo; set => SetProperty(ref _modelo, value); }
    public string NoSerie { get => _noSerie; set => SetProperty(ref _noSerie, value); }
    public string Marca { get => _marca; set => SetProperty(ref _marca, value); }
    public bool EsFuncional { get => _esFuncional; set => SetProperty(ref _esFuncional, value); }
    public string TipoEquipoRed { get => _tipoEquipoRed; set => SetProperty(ref _tipoEquipoRed, value); }
    public string NoPuertosEthernet { get => _noPuertosEthernet; set => SetProperty(ref _noPuertosEthernet, value); }
    public string Material { get => _material; set => SetProperty(ref _material, value); }
    public string Alto { get => _alto; set => SetProperty(ref _alto, value); }
    public string Largo { get => _largo; set => SetProperty(ref _largo, value); }
    public string Ancho { get => _ancho; set => SetProperty(ref _ancho, value); }
    public string MensajeError { get => _mensajeError; private set => SetProperty(ref _mensajeError, value); }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("idActivo", out object? valor)) int.TryParse(valor?.ToString(), out _idActivo);
        _ = CargarAsync();
    }

    public async Task CargarAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            ActualizarColeccion(Bodegas, await _activoService.ObtenerBodegasAsync());
            if (_idActivo > 0)
            {
                Activo activo = await _activoService.ObtenerPorIdAsync(_idActivo)
                    ?? throw new InvalidOperationException("El activo ya no existe");
                RellenarFormulario(activo);
                Title = "Editar activo";
            }
            else
            {
                BodegaSeleccionada = Bodegas.FirstOrDefault(b => b.Tipo == TipoBodega.Activa);
            }
            OnPropertyChanged(nameof(EsNuevo));
            OnPropertyChanged(nameof(TextoBoton));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeError = "No se pudo preparar el formulario";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task GuardarAsync()
    {
        MensajeError = string.Empty;
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            MensajeError = "El nombre es obligatorio";
            return;
        }
        if (BodegaSeleccionada is null)
        {
            MensajeError = "Selecciona una bodega";
            return;
        }
        if (EsEquipoRed && (!int.TryParse(NoPuertosEthernet, out int puertos) || puertos <= 0))
        {
            MensajeError = "Los puertos Ethernet deben ser un número mayor que cero";
            return;
        }
        if (!DimensionesValidas())
        {
            MensajeError = "Las dimensiones deben ser números positivos expresados en centímetros";
            return;
        }

        IsBusy = true;
        try
        {
            Activo activo = ConstruirActivo();
            if (EsNuevo) await _activoService.CrearAsync(activo);
            else await _activoService.ActualizarAsync(activo);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeError = ex is ArgumentException or InvalidOperationException ? ex.Message : "No se pudo guardar el activo";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private Activo ConstruirActivo()
    {
        Activo activo = TipoSeleccionado switch
        {
            "EquipoRed" => new EquipoRed
            {
                TipoEquipoRed = Limpiar(TipoEquipoRed),
                NoPuertosEthernet = int.Parse(NoPuertosEthernet)
            },
            "Oficina" => new ActivoOficina
            {
                TipoActivo = "Oficina",
                Material = Limpiar(Material),
                Alto = double.Parse(Alto, CultureInfo.CurrentCulture),
                Largo = double.Parse(Largo, CultureInfo.CurrentCulture),
                Ancho = double.Parse(Ancho, CultureInfo.CurrentCulture)
            },
            _ => new Electronico()
        };
        activo.IdActivo = _idActivo;
        activo.Nombre = Nombre;
        activo.Color = Limpiar(Color);
        activo.TipoAdquisicion = Enum.Parse<TipoAdquisicion>(TipoAdquisicion);
        activo.Estado = Enum.Parse<EstadoActivo>(EstadoSeleccionado);
        activo.FechaDeAdquisicion = FechaAdquisicion;
        activo.BodegaActual = BodegaSeleccionada;
        if (activo is Electronico electronico)
        {
            electronico.Modelo = Limpiar(Modelo);
            electronico.NoSerie = Limpiar(NoSerie);
            electronico.Marca = Limpiar(Marca);
            electronico.EsFuncional = EsFuncional;
        }
        return activo;
    }

    private void RellenarFormulario(Activo activo)
    {
        Nombre = activo.Nombre;
        Color = activo.Color ?? string.Empty;
        TipoAdquisicion = activo.TipoAdquisicion.ToString();
        EstadoSeleccionado = activo.Estado.ToString();
        FechaAdquisicion = activo.FechaDeAdquisicion;
        BodegaSeleccionada = Bodegas.FirstOrDefault(b => b.IdBodega == activo.BodegaActual?.IdBodega);
        TipoSeleccionado = activo switch { EquipoRed => "EquipoRed", Electronico => "Electronico", _ => "Oficina" };
        if (activo is Electronico electronico)
        {
            Modelo = electronico.Modelo ?? string.Empty;
            NoSerie = electronico.NoSerie ?? string.Empty;
            Marca = electronico.Marca ?? string.Empty;
            EsFuncional = electronico.EsFuncional;
        }
        if (activo is EquipoRed equipoRed)
        {
            TipoEquipoRed = equipoRed.TipoEquipoRed ?? string.Empty;
            NoPuertosEthernet = equipoRed.NoPuertosEthernet.ToString();
        }
        if (activo is ActivoOficina oficina)
        {
            Material = oficina.Material ?? string.Empty;
            Alto = oficina.Alto.ToString(CultureInfo.CurrentCulture);
            Largo = oficina.Largo.ToString(CultureInfo.CurrentCulture);
            Ancho = oficina.Ancho.ToString(CultureInfo.CurrentCulture);
        }
    }

    private bool DimensionesValidas() => !EsOficina ||
        (DimensionValida(Alto) && DimensionValida(Largo) && DimensionValida(Ancho));

    private static bool DimensionValida(string valor) =>
        double.TryParse(valor, NumberStyles.Float, CultureInfo.CurrentCulture, out double dimension) && dimension >= 0;

    private static string? Limpiar(string valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    protected override void OnIsBusyChanged() => GuardarCommand.ChangeCanExecute();
}
