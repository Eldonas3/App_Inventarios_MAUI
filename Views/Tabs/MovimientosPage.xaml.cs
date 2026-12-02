using Inventarios.ViewModels;

namespace Inventarios.Views.Tabs;

public partial class MovimientosPage : ContentPage
{
    private readonly MovimientosViewModel _viewModel;

    public MovimientosPage(MovimientosViewModel viewModel)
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
