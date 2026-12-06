using System.IO.Compression;
using FileAnalysis.UseCases.Analysis;

namespace FileAnalysis.Infrastructure.Archives;

internal sealed class ZipArtifactInspector : IArtifactInspector
{
    private const long MaxTextLength = 1000000;

    public async Task<InspectedArtifact> InspectAsync(Stream content, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);

        var size = buffer.Length;
        buffer.Position = 0;

        try
        {
            using var archive = new ZipArchive(buffer, ZipArchiveMode.Read);
            var entries = new List<ArchiveEntry>();

            foreach (var entry in archive.Entries){
                if (entry.Name.Length == 0){
                    continue;
                }

                var text = await ReadTextAsync(entry, cancellationToken);
                entries.Add(new ArchiveEntry(entry.FullName, entry.Length, text));
            }

            return new InspectedArtifact(size, true, entries);
        }
        catch (InvalidDataException)
        {
            return new InspectedArtifact(size, false, new List<ArchiveEntry>());
        }
    }
    private static async Task<string?> ReadTextAsync(ZipArchiveEntry entry, CancellationToken ct)
    {
        var isSource = entry.FullName.EndsWith(".cs", StringComparison.OrdinalIgnoreCase);
        if (!isSource || entry.Length > MaxTextLength)
        {
            return null;
        }

        await using var stream = entry.Open();
        using var reader = new StreamReader(stream);

        return await reader.ReadToEndAsync(ct);
    }   
}
