using Inventarios.Services;
using Inventarios.Services.Interfaces;
using Inventarios.ViewModels;
using Inventarios.Views.Activos;
using Inventarios.Views.Auth;
using Inventarios.Views.Modals;
using Inventarios.Views.Solicitudes;
using Inventarios.Views.Tabs;
using Microsoft.Extensions.Logging;

namespace Inventarios;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<SqlConnectionFactory>();
        builder.Services.AddSingleton<IUsuarioRepository, SqlUsuarioRepository>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<IActivoService, ActivoService>();
        builder.Services.AddSingleton<ISolicitudService, SolicitudService>();
        builder.Services.AddSingleton<IMovimientoService, MovimientoService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<ActivosViewModel>();
        builder.Services.AddTransient<ActivoDetalleViewModel>();
        builder.Services.AddTransient<ActivoFormViewModel>();
        builder.Services.AddTransient<SolicitudesViewModel>();
        builder.Services.AddTransient<SolicitudFormViewModel>();
        builder.Services.AddTransient<MovimientosViewModel>();
        builder.Services.AddTransient<AsignacionModalViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<ActivosPage>();
        builder.Services.AddTransient<ActivoDetallePage>();
        builder.Services.AddTransient<ActivoFormPage>();
        builder.Services.AddTransient<SolicitudesPage>();
        builder.Services.AddTransient<SolicitudFormPage>();
        builder.Services.AddTransient<MovimientosPage>();
        builder.Services.AddTransient<AsignacionBottomSheet>();
        builder.Services.AddTransient<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
