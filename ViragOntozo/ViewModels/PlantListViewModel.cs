using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ViragOntozo.Models;
using ViragOntozo.Services;
using ViragOntozo.Views;

namespace ViragOntozo.ViewModels;

public partial class PlantListViewModel : ObservableObject
{
    private readonly PlantDatabase _database;

    public ObservableCollection<Plant> Plants { get; } = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string summaryText = string.Empty;

    [ObservableProperty]
    private bool hasDuePlants;

    public PlantListViewModel(PlantDatabase database)
    {
        _database = database;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            IsBusy = true;

            var plants = await _database.GetPlantsAsync();

            Plants.Clear();
            foreach (var plant in plants)
                Plants.Add(plant);

            UpdateSummary();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdateSummary()
    {
        var dueCount = Plants.Count(p => p.IsDue);
        HasDuePlants = dueCount > 0;

        if (Plants.Count == 0)
            SummaryText = "Még nincs felvett növényed.";
        else if (dueCount == 0)
            SummaryText = $"Mind a(z) {Plants.Count} növényed rendben van!";
        else
            SummaryText = $"{dueCount} növényt kell ma meglocsolni.";
    }

    [RelayCommand]
    private async Task AddPlantAsync()
    {
        await Shell.Current.GoToAsync(nameof(PlantEditPage));
    }

    [RelayCommand]
    private async Task OpenPlantAsync(Plant? plant)
    {
        if (plant is null)
            return;

        await Shell.Current.GoToAsync($"{nameof(PlantDetailPage)}?id={plant.Id}");
    }


    [RelayCommand]
    private async Task WaterAsync(Plant? plant)
    {
        if (plant is null)
            return;

        await _database.WaterPlantAsync(plant, DateTime.Now);
        await LoadAsync();
    }
}
