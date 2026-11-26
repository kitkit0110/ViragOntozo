using ViragOntozo.ViewModels;

namespace ViragOntozo.Views;

public partial class PlantEditPage : ContentPage
{
    public PlantEditPage(PlantEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
