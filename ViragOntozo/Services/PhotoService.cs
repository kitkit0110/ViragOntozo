namespace ViragOntozo.Services;

/// <summary>
/// Fénykép készítése a kamerával vagy kiválasztása a galériából.
/// A képet átmásoljuk az alkalmazás saját mappájába, így később is elérhető marad.
/// </summary>
public class PhotoService
{
    public async Task<string?> TakePhotoAsync()
    {
        if (!MediaPicker.Default.IsCaptureSupported)
        {
            await Shell.Current.DisplayAlert("Kamera", "Ezen az eszközön nem érhető el a kamera.", "OK");
            return null;
        }

        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            await Shell.Current.DisplayAlert("Engedély szükséges",
                "A fénykép készítéséhez engedélyezd a kamera használatát.", "OK");
            return null;
        }

        var photo = await MediaPicker.Default.CapturePhotoAsync(new MediaPickerOptions
        {
            Title = "Fotó a növényről"
        });

        return await SaveToAppFolderAsync(photo);
    }

    public async Task<string?> PickPhotoAsync()
    {
        var photo = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
        {
            Title = "Válassz képet"
        });

        return await SaveToAppFolderAsync(photo);
    }

    private static async Task<string?> SaveToAppFolderAsync(FileResult? photo)
    {
        if (photo is null)
            return null; // a felhasználó megszakította

        var folder = Path.Combine(FileSystem.AppDataDirectory, "photos");
        Directory.CreateDirectory(folder);

        var extension = Path.GetExtension(photo.FileName);
        if (string.IsNullOrEmpty(extension))
            extension = ".jpg";

        var targetPath = Path.Combine(folder, $"{Guid.NewGuid()}{extension}");

        await using var source = await photo.OpenReadAsync();
        await using var target = File.OpenWrite(targetPath);
        await source.CopyToAsync(target);

        return targetPath;
    }
}
