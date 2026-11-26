using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ViragOntozo.Models;
using ViragOntozo.Services;
using ViragOntozo.Views;

namespace ViragOntozo.ViewModels;

public partial class PlantDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly PlantDatabase _database;
    private int _plantId;

    [ObservableProperty]
    private Plant? plant;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoLogs))]
    private bool hasLogs;

    public bool HasNoLogs => !HasLogs;

    public ObservableCollection<WateringLog> Logs { get; } = new();

    public PlantDetailViewModel(PlantDatabase database)
    {
        _database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var value) && int.TryParse(value?.ToString(), out var id))
            _plantId = id;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        Plant = await _database.GetPlantAsync(_plantId);

        if (Plant is null)
        {
            await Shell.Current.GoToAsync("..");
            return;
        }

        var logs = await _database.GetLogsAsync(_plantId);
        Logs.Clear();
        foreach (var log in logs)
            Logs.Add(log);

        HasLogs = Logs.Count > 0;
    }

    [RelayCommand]
    private async Task WaterAsync()
    {
        if (Plant is null)
            return;

        var note = await Shell.Current.DisplayPromptAsync(
            "Öntözés rögzítése",
            $"Meglocsoltad: {Plant.Name}\nMegjegyzés (nem kötelező):",
            accept: "Mentés",
            cancel: "Mégse",
            placeholder: "pl. tápoldattal");


        if (note is null)
            return;

        await _database.WaterPlantAsync(Plant, DateTime.Now,
            string.IsNullOrWhiteSpace(note) ? null : note.Trim());

        await LoadAsync();
    }

    [RelayCommand]
    private async Task EditAsync()
    {
        if (Plant is null)
            return;

        await Shell.Current.GoToAsync($"{nameof(PlantEditPage)}?id={Plant.Id}");
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Plant is null)
            return;

        var confirm = await Shell.Current.DisplayAlert(
            "Törlés",
            $"Biztosan törlöd: {Plant.Name}?\nAz öntözési napló és a fotó is törlődik.",
            "Törlés", "Mégse");

        if (!confirm)
            return;

        await _database.DeletePlantAsync(Plant);
        await Shell.Current.GoToAsync("..");
    }


    [RelayCommand]
    private async Task ShareTextAsync()
    {
        if (Plant is null)
            return;

        var text =
            $"🌱 {Plant.Name}\n" +
            $"Öntözés: {Plant.IntervalText}\n" +
            $"Utoljára locsolva: {Plant.LastWatered:yyyy. MM. dd.}\n" +
            $"Következő öntözés: {Plant.NextWatering:yyyy. MM. dd.}\n" +
            (Plant.HasNotes ? $"Megjegyzés: {Plant.Notes}\n" : string.Empty) +
            "\n(Virágöntöző alkalmazás)";

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = $"{Plant.Name} megosztása",
            Subject = $"Növényem: {Plant.Name}",
            Text = text
        });
    }

    [RelayCommand]
    private async Task SharePhotoAsync()
    {
        if (Plant is null || !Plant.HasPhoto)
            return;

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = $"{Plant.Name} fotója",
            File = new ShareFile(Plant.PhotoPath!)
        });
    }
}
