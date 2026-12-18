using MauiDemoApp.Models;
using System.Text.Json;

namespace MauiDemoApp.Services;

public class OstosService
{
    private const string FileName = "ostokset.json";

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true, //"nimi" = "Nimi" = "NIMI"
        WriteIndented = true //kaunis JSON
    };

    private string DataFilePath =>
        Path.Combine(FileSystem.AppDataDirectory, FileName);

    public async Task<List<Ostos>> LoadOstoksetAsync()
    {
        if (!File.Exists(DataFilePath))
        {
            List<Ostos> initialOstokset = await LoadInitialOstoksetAsync();
            await SaveOstoksetAsync(initialOstokset);// tallennetaan heti AppDataDirectoryyn
            return initialOstokset;
        }

        string json = await File.ReadAllTextAsync(DataFilePath);

        List<Ostos>? lista = JsonSerializer.Deserialize<List<Ostos>>(json, _jsonOptions);

        if (lista == null)
        {
            return new List<Ostos>();
        }
        else
        {
            return lista;
        }
    }

    public async Task SaveOstoksetAsync(IEnumerable<Ostos> ostokset) // IEnumerable, koska metodia kutsutaan sekä List<Ostos>:lla (LoadOstoksetAsync) että ObservableCollection<Ostos>:lla (OstosRepo)
    {
        string json = JsonSerializer.Serialize(ostokset, _jsonOptions);
        await File.WriteAllTextAsync(DataFilePath, json);
    }

    private async Task<List<Ostos>> LoadInitialOstoksetAsync()
    {
        using Stream stream =
            await FileSystem.Current.OpenAppPackageFileAsync(FileName);

        using StreamReader reader = new(stream);
        string json = await reader.ReadToEndAsync();

        // ks. täysi muoto ylempää
        return JsonSerializer.Deserialize<List<Ostos>>(json, _jsonOptions) ?? new List<Ostos>();
    }
}

