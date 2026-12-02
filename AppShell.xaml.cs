using Inventarios.Views.Activos;
using Inventarios.Views.Modals;
using Inventarios.Views.Solicitudes;
using Inventarios.Views.Tabs;
using Microsoft.Extensions.DependencyInjection;

namespace Inventarios;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();
        TabBar tabBar = new();
        tabBar.Items.Add(CrearPestana(services.GetRequiredService<DashboardPage>(), "Inicio", "icon_home.png"));
        tabBar.Items.Add(CrearPestana(services.GetRequiredService<ActivosPage>(), "Activos", "icon_inventory.png"));
        tabBar.Items.Add(CrearPestana(services.GetRequiredService<SolicitudesPage>(), "Solicitudes", "icon_requests.png"));
        tabBar.Items.Add(CrearPestana(services.GetRequiredService<MovimientosPage>(), "Movimientos", "icon_history.png"));
        Items.Add(tabBar);

        Routing.RegisterRoute("ActivoDetallePage", typeof(ActivoDetallePage));
        Routing.RegisterRoute("ActivoFormPage", typeof(ActivoFormPage));
        Routing.RegisterRoute("SolicitudFormPage", typeof(SolicitudFormPage));
        Routing.RegisterRoute("AsignacionBottomSheet", typeof(AsignacionBottomSheet));
    }

    private static ShellContent CrearPestana(ContentPage pagina, string titulo, string icono) => new()
    {
        Title = titulo,
        Route = pagina.GetType().Name,
        Icon = ImageSource.FromFile(icono),
        Content = pagina
    };
}
