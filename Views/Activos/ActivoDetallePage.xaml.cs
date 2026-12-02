using Inventarios.ViewModels;

namespace Inventarios.Views.Activos;

public partial class ActivoDetallePage : ContentPage
{
    private readonly ActivoDetalleViewModel _viewModel;

    public ActivoDetallePage(ActivoDetalleViewModel viewModel)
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
