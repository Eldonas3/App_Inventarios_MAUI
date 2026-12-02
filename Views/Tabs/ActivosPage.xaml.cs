using Inventarios.ViewModels;

namespace Inventarios.Views.Tabs;

public partial class ActivosPage : ContentPage
{
    private readonly ActivosViewModel _viewModel;

    public ActivosPage(ActivosViewModel viewModel)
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
