using System.Collections.ObjectModel;
using System.Globalization;
using Inventarios.Models;
using Inventarios.Models.Enums;
using Inventarios.Services.Interfaces;

namespace Inventarios.ViewModels;

public sealed class SolicitudFormViewModel : BaseViewModel
{
    private readonly ISolicitudService _solicitudService;
    private readonly IActivoService _activoService;
    private readonly IAuthService _authService;
    private string _motivo = string.Empty;
    private string _mensajeError = string.Empty;
    private string _tipoSeleccionado = "Electronico";
    private Bodega? _bodegaSeleccionada;
    private string _nombre = string.Empty;
    private string _color = string.Empty;
    private string _tipoAdquisicion = "Comprado";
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

    public SolicitudFormViewModel(ISolicitudService solicitudService, IActivoService activoService, IAuthService authService)
    {
        _solicitudService = solicitudService;
        _activoService = activoService;
        _authService = authService;
        Title = "Solicitar nuevos activos";
        CargarCommand = new Command(async () => await CargarAsync());
        AgregarActivoCommand = new Command(AgregarActivo);
        QuitarActivoCommand = new Command<Activo>(QuitarActivo);
        GuardarCommand = new Command(async () => await GuardarAsync());
        CancelarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public ObservableCollection<Activo> ActivosSolicitados { get; } = new();
    public ObservableCollection<Bodega> Bodegas { get; } = new();
    public IReadOnlyList<string> Tipos { get; } = new[] { "Electronico", "EquipoRed", "Oficina" };
    public IReadOnlyList<string> TiposAdquisicion { get; } = new[] { "Comprado", "Rentado" };
    public Command CargarCommand { get; }
    public Command AgregarActivoCommand { get; }
    public Command<Activo> QuitarActivoCommand { get; }
    public Command GuardarCommand { get; }
    public Command CancelarCommand { get; }
    public int CantidadActivos => ActivosSolicitados.Count;
    public bool EsElectronico => TipoSeleccionado is "Electronico" or "EquipoRed";
    public bool EsEquipoRed => TipoSeleccionado == "EquipoRed";
    public bool EsOficina => TipoSeleccionado == "Oficina";
    public string Motivo { get => _motivo; set => SetProperty(ref _motivo, value); }
    public string MensajeError { get => _mensajeError; private set => SetProperty(ref _mensajeError, value); }
    public Bodega? BodegaSeleccionada { get => _bodegaSeleccionada; set => SetProperty(ref _bodegaSeleccionada, value); }
    public string Nombre { get => _nombre; set => SetProperty(ref _nombre, value); }
    public string Color { get => _color; set => SetProperty(ref _color, value); }
    public string TipoAdquisicion { get => _tipoAdquisicion; set => SetProperty(ref _tipoAdquisicion, value); }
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

    public async Task CargarAsync()
    {
        if (IsBusy || Bodegas.Count > 0) return;
        IsBusy = true;
        try
        {
            IReadOnlyList<Bodega> bodegas = await _activoService.ObtenerBodegasAsync();
            ActualizarColeccion(Bodegas, bodegas.Where(b => b.Tipo == TipoBodega.Activa));
            BodegaSeleccionada = Bodegas.FirstOrDefault();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeError = "No se pudieron cargar las bodegas";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void AgregarActivo()
    {
        MensajeError = string.Empty;
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            MensajeError = "Escribe el nombre del activo";
            return;
        }
        if (BodegaSeleccionada is null)
        {
            MensajeError = "Selecciona una bodega";
            return;
        }
        if (EsElectronico && string.IsNullOrWhiteSpace(NoSerie))
        {
            MensajeError = "El número de serie es obligatorio para activos electrónicos";
            return;
        }
        if (EsEquipoRed && (!int.TryParse(NoPuertosEthernet, out int puertos) || puertos <= 0))
        {
            MensajeError = "Los puertos Ethernet deben ser un número mayor que cero";
            return;
        }
        if (!DimensionesValidas())
        {
            MensajeError = "Las dimensiones deben ser números positivos en centímetros";
            return;
        }

        ActivosSolicitados.Add(ConstruirActivo());
        OnPropertyChanged(nameof(CantidadActivos));
        LimpiarCaptura();
    }

    private void QuitarActivo(Activo? activo)
    {
        if (activo is null) return;
        ActivosSolicitados.Remove(activo);
        OnPropertyChanged(nameof(CantidadActivos));
    }

    private async Task GuardarAsync()
    {
        if (ActivosSolicitados.Count == 0)
        {
            MensajeError = "Agrega al menos un activo nuevo";
            return;
        }
        if (string.IsNullOrWhiteSpace(Motivo))
        {
            MensajeError = "Escribe el motivo de la solicitud";
            return;
        }
        if (_authService.UsuarioActual is not Empleado solicitante)
        {
            MensajeError = "La sesión actual no puede crear solicitudes";
            return;
        }

        IsBusy = true;
        try
        {
            Solicitud solicitud = new()
            {
                Solicitante = solicitante,
                ActivosNuevos = ActivosSolicitados.ToList(),
                Tipo = TipoSolicitud.Ingreso,
                Motivo = Motivo.Trim(),
                FechaSolicitud = DateTime.Now
            };
            await _solicitudService.CrearAsync(solicitud);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MensajeError = ex is ArgumentException or InvalidOperationException ? ex.Message : "No se pudo guardar la solicitud";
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
        activo.Nombre = Nombre;
        activo.Color = Limpiar(Color);
        activo.TipoAdquisicion = Enum.Parse<TipoAdquisicion>(TipoAdquisicion);
        activo.Estado = EstadoActivo.Disponible;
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

    private void LimpiarCaptura()
    {
        Nombre = string.Empty;
        Color = string.Empty;
        Modelo = string.Empty;
        NoSerie = string.Empty;
        Marca = string.Empty;
        TipoEquipoRed = string.Empty;
        NoPuertosEthernet = "1";
        Material = string.Empty;
        Alto = "0";
        Largo = "0";
        Ancho = "0";
        EsFuncional = true;
        FechaAdquisicion = DateTime.Today;
    }

    private bool DimensionesValidas() => !EsOficina ||
        (DimensionValida(Alto) && DimensionValida(Largo) && DimensionValida(Ancho));

    private static bool DimensionValida(string valor) =>
        double.TryParse(valor, NumberStyles.Float, CultureInfo.CurrentCulture, out double dimension) && dimension >= 0;

    private static string? Limpiar(string valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
