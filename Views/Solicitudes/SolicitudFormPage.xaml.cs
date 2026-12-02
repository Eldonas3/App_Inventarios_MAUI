using Inventarios.ViewModels;

namespace Inventarios.Views.Solicitudes;

public partial class SolicitudFormPage : ContentPage
{
    private readonly SolicitudFormViewModel _viewModel;

    public SolicitudFormPage(SolicitudFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarAsync();
    }
}
