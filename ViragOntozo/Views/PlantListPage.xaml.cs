using ViragOntozo.ViewModels;

namespace ViragOntozo.Views;

public partial class PlantListPage : ContentPage
{
    private readonly PlantListViewModel _viewModel;

    public PlantListPage(PlantListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Minden megjelenéskor frissítjük a listát (pl. szerkesztés vagy törlés után)
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCommand.Execute(null);
    }
}
