using FileStoring.UseCases;

namespace FileStoring.Infrastructure.Files;

internal sealed class LocalArtifactStorage : IArtifactStorage
{
    private readonly string _directory;

    public LocalArtifactStorage(string dataDirectory)
    {
        _directory = Path.Combine(dataDirectory, "artifacts");
        Directory.CreateDirectory(_directory);
    }

    public async Task SaveAsync(Guid artifactId, Stream content, CancellationToken cancellationToken)
    {
        await using var target = File.Create(GetPath(artifactId));
        await content.CopyToAsync(target, cancellationToken);
    }

    public Stream? OpenRead(Guid artifactId)
    {
        var path = GetPath(artifactId);

        return File.Exists(path) ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read) : null;
    }

    private string GetPath(Guid artifactId) => Path.Combine(_directory, $"{artifactId:N}.bin");

}
