namespace FileStoring.UseCases;

public interface IArtifactStorage
{
    Task SaveAsync(Guid artifactId, Stream content, CancellationToken cancellationToken);

    Stream? OpenRead(Guid artifactId);
    
}
