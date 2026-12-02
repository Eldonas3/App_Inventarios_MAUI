using Inventarios.ViewModels;

namespace Inventarios.Views.Tabs;

public partial class SolicitudesPage : ContentPage
{
    private readonly SolicitudesViewModel _viewModel;

    public SolicitudesPage(SolicitudesViewModel viewModel)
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
