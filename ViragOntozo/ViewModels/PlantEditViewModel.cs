using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ViragOntozo.Models;
using ViragOntozo.Services;

namespace ViragOntozo.ViewModels;


/// Új növény felvétele, illetve meglévő növény szerkesztése.

public partial class PlantEditViewModel : ObservableObject, IQueryAttributable
{
    private readonly PlantDatabase _database;
    private readonly PhotoService _photoService;

    private Plant _plant = new();
    private string? _originalPhotoPath;

    [ObservableProperty]
    private string title = "Új növény";

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IntervalText))]
    private double wateringIntervalDays = 7;

    [ObservableProperty]
    private DateTime lastWatered = DateTime.Today;

    [ObservableProperty]
    private string? notes;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhoto))]
    [NotifyPropertyChangedFor(nameof(DisplayPhoto))]
    private string? photoPath;

    public bool HasPhoto => !string.IsNullOrEmpty(PhotoPath);

    public string DisplayPhoto => HasPhoto ? PhotoPath! : "plant_placeholder.png";

    public string IntervalText => (int)WateringIntervalDays == 1
        ? "Minden nap"
        : $"{(int)WateringIntervalDays} naponta";

    public DateTime Today => DateTime.Today;

    public PlantEditViewModel(PlantDatabase database, PhotoService photoService)
    {
        _database = database;
        _photoService = photoService;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var value) || !int.TryParse(value?.ToString(), out var id))
            return; 

        var plant = await _database.GetPlantAsync(id);
        if (plant is null)
            return;

        _plant = plant;
        _originalPhotoPath = plant.PhotoPath;

        Title = "Növény szerkesztése";
        Name = plant.Name;
        WateringIntervalDays = plant.WateringIntervalDays;
        LastWatered = plant.LastWatered.Date;
        Notes = plant.Notes;
        PhotoPath = plant.PhotoPath;
    }

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        var path = await _photoService.TakePhotoAsync();
        if (path is not null)
            ReplacePhoto(path);
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        var path = await _photoService.PickPhotoAsync();
        if (path is not null)
            ReplacePhoto(path);
    }

    [RelayCommand]
    private void RemovePhoto()
    {
        ReplacePhoto(null);
    }

    /// <summary>
    /// Ha a szerkesztés közben készült (még el nem mentett) kép lecserélődik, azt rögtön töröljük.
    /// Az eredeti képet csak mentéskor töröljük, hogy a "Vissza" gomb ne veszítse el.
    /// </summary>
    private void ReplacePhoto(string? newPath)
    {
        if (PhotoPath is not null && PhotoPath != _originalPhotoPath && File.Exists(PhotoPath))
            File.Delete(PhotoPath);

        PhotoPath = newPath;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlert("Hiányzó adat", "Add meg a növény nevét!", "OK");
            return;
        }

        var interval = (int)WateringIntervalDays;
        if (interval < 1)
        {
            await Shell.Current.DisplayAlert("Hibás adat", "Az öntözési gyakoriság legalább 1 nap legyen!", "OK");
            return;
        }

        
        if (_originalPhotoPath is not null && _originalPhotoPath != PhotoPath && File.Exists(_originalPhotoPath))
            File.Delete(_originalPhotoPath);

        
        var lastWatered = LastWatered.Date > DateTime.Today ? DateTime.Today : LastWatered.Date;

        if (_plant.LastWatered.Date != lastWatered)
            _plant.LastWatered = lastWatered;

        _plant.Name = Name.Trim();
        _plant.WateringIntervalDays = interval;
        _plant.Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim();
        _plant.PhotoPath = PhotoPath;

        await _database.SavePlantAsync(_plant);
        await Shell.Current.GoToAsync("..");
    }
}
