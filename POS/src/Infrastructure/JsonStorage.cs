using System.Text.Json;
using POS.Infrastructure.Dtos;

namespace POS.Infrastructure;

internal sealed class JsonStorage(string filePath = "data.json") : IDataStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    
    public StorageDto Load()
    {
        if (!File.Exists(filePath))
        {
            return new StorageDto();
        }

        var json = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new StorageDto();
        }

        return JsonSerializer.Deserialize<StorageDto>(json) ?? 
        throw new InvalidOperationException($"Не получилось десериализовать данные из {filePath}");
    }

    public void Save(StorageDto database)
    {
        var json = JsonSerializer.Serialize(database, SerializerOptions);
        File.WriteAllText(filePath, json);
    }

}
