using Inventarios.ViewModels;

namespace Inventarios.Views.Modals;

public partial class AsignacionBottomSheet : ContentPage
{
    public AsignacionBottomSheet(AsignacionModalViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
