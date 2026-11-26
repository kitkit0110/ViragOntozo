using ViragOntozo.ViewModels;

namespace ViragOntozo.Views;

public partial class PlantDetailPage : ContentPage
{
    private readonly PlantDetailViewModel _viewModel;

    public PlantDetailPage(PlantDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Szerkesztésből visszatérve is frissüljenek az adatok
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCommand.Execute(null);
    }
}
