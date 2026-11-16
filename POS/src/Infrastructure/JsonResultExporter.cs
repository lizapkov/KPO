using System.Text.Encodings.Web;
using System.Text.Json;
using POS.Application;

namespace POS.Infrastructure;

internal sealed class JsonResultExporter : IResultExporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public void Export(IReadOnlyList<StudentResult> results, string path)
    {
        string json = JsonSerializer.Serialize(results, Options);
        File.WriteAllText(path, json);
    }
}
