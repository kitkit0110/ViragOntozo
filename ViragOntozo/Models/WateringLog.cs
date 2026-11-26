using SQLite;

namespace ViragOntozo.Models;


public class WateringLog
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int PlantId { get; set; }

    public DateTime WateredAt { get; set; }

    public string? Note { get; set; }

    [Ignore]
    public bool HasNote => !string.IsNullOrWhiteSpace(Note);
}
