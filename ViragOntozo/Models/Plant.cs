using SQLite;

namespace ViragOntozo.Models;


public class Plant
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Name { get; set; } = string.Empty;

    public int WateringIntervalDays { get; set; } = 7;

    public DateTime LastWatered { get; set; } = DateTime.Today;

    public string? PhotoPath { get; set; }

    public string? Notes { get; set; }

    
    [Ignore]
    public DateTime NextWatering => LastWatered.Date.AddDays(WateringIntervalDays);

    [Ignore]
    public int DaysUntilWatering => (NextWatering - DateTime.Today).Days;

    [Ignore]
    public bool IsDue => DaysUntilWatering <= 0;

    [Ignore]
    public string StatusText
    {
        get
        {
            var days = DaysUntilWatering;
            return days switch
            {
                < 0 => $"{-days} napja késik az öntözés!",
                0 => "Ma kell meglocsolni!",
                1 => "Holnap kell meglocsolni",
                _ => $"{days} nap múlva kell meglocsolni"
            };
        }
    }

    [Ignore]
    public Color StatusColor => DaysUntilWatering switch
    {
        < 0 => Color.FromArgb("#C62828"),
        0 => Color.FromArgb("#EF6C00"),
        _ => Color.FromArgb("#2E7D32")
    };

    [Ignore]
    public string IntervalText => WateringIntervalDays == 1 ? "Minden nap" : $"{WateringIntervalDays} naponta";

    [Ignore]
    public bool HasPhoto => !string.IsNullOrEmpty(PhotoPath) && File.Exists(PhotoPath);

    /// <summary>Ha nincs fotó, egy alapértelmezett képet mutatunk.</summary>
    [Ignore]
    public string DisplayPhoto => HasPhoto ? PhotoPath! : "plant_placeholder.png";

    [Ignore]
    public bool HasNotes => !string.IsNullOrWhiteSpace(Notes);
}
