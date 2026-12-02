using Inventarios.ViewModels;

namespace Inventarios.Views.Activos;

public partial class ActivoFormPage : ContentPage
{
    public ActivoFormPage(ActivoFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
