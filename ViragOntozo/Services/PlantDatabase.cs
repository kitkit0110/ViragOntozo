using SQLite;
using ViragOntozo.Models;

namespace ViragOntozo.Services;


public class PlantDatabase
{
    private const string DatabaseFileName = "viragontozo.db3";

    private SQLiteAsyncConnection? _database;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_database is not null)
            return _database;

        var path = Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
        _database = new SQLiteAsyncConnection(path,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        await _database.CreateTableAsync<Plant>();
        await _database.CreateTableAsync<WateringLog>();

        return _database;
    }

    
    public async Task<List<Plant>> GetPlantsAsync()
    {
        var db = await GetConnectionAsync();
        var plants = await db.Table<Plant>().ToListAsync();
        return plants.OrderBy(p => p.NextWatering).ThenBy(p => p.Name).ToList();
    }

    public async Task<Plant?> GetPlantAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Plant>().Where(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task SavePlantAsync(Plant plant)
    {
        var db = await GetConnectionAsync();
        if (plant.Id != 0)
            await db.UpdateAsync(plant);
        else
            await db.InsertAsync(plant);
    }

    /// <summary>Törli a növényt, a hozzá tartozó naplót és a fényképet is.</summary>
    public async Task DeletePlantAsync(Plant plant)
    {
        var db = await GetConnectionAsync();

        await db.Table<WateringLog>().DeleteAsync(l => l.PlantId == plant.Id);
        await db.DeleteAsync(plant);

        if (!string.IsNullOrEmpty(plant.PhotoPath) && File.Exists(plant.PhotoPath))
            File.Delete(plant.PhotoPath);
    }


    public async Task<List<WateringLog>> GetLogsAsync(int plantId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<WateringLog>()
            .Where(l => l.PlantId == plantId)
            .OrderByDescending(l => l.WateredAt)
            .ToListAsync();
    }

   
    public async Task WaterPlantAsync(Plant plant, DateTime wateredAt, string? note = null)
    {
        var db = await GetConnectionAsync();

        await db.InsertAsync(new WateringLog
        {
            PlantId = plant.Id,
            WateredAt = wateredAt,
            Note = note
        });

        plant.LastWatered = wateredAt;
        await db.UpdateAsync(plant);
    }
}
