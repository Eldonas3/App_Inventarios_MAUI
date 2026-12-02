using Inventarios.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Inventarios.Views.Auth;

public partial class LoginPage : ContentPage
{
    private readonly IServiceProvider _services;

    public LoginPage(LoginViewModel viewModel, IServiceProvider services)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _services = services;
        viewModel.SesionIniciada += OnSesionIniciada;
    }

    private void OnSesionIniciada(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (Application.Current?.Windows.FirstOrDefault() is Window ventana)
                ventana.Page = _services.GetRequiredService<AppShell>();
        });
    }
}
