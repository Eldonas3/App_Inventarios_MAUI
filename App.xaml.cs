using Inventarios.Views.Auth;

namespace Inventarios;

public partial class App : Application
{
    private readonly LoginPage _loginPage;

    public App(LoginPage loginPage)
    {
        InitializeComponent();
        _loginPage = loginPage;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        Window ventana = new(_loginPage);
#if WINDOWS
        ventana.Width = 430;
        ventana.Height = 780;
#endif
        return ventana;
    }
}
