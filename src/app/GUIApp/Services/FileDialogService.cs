using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace GUIApp.Services;

public sealed record PickedFile(string Name, string Content);

/// <summary>
/// Wybór pliku z grafem. Interfejs oddziela ViewModel od kontrolek (i pozwala go testować).
/// </summary>
public interface IFileDialogService
{
    public Task<PickedFile?> OpenGraphFileAsync();
}

public sealed class FileDialogService(TopLevel owner) : IFileDialogService
{
    private static readonly FilePickerFileType GraphFiles = new("Graf (*.txt)") { Patterns = ["*.txt"] };

    public async Task<PickedFile?> OpenGraphFileAsync()
    {
        var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Wczytaj graf",
            AllowMultiple = false,
            FileTypeFilter = [GraphFiles, FilePickerFileTypes.All],
        });
        if (files.Count == 0)
        {
            return null;
        }

        await using var stream = await files[0].OpenReadAsync();
        using var reader = new StreamReader(stream);
        return new PickedFile(Path.GetFileNameWithoutExtension(files[0].Name), await reader.ReadToEndAsync());
    }
}
