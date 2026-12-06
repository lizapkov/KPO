namespace FileStoring.UseCases.Submissions.DownloadArtifact;

public interface IDownloadArtifactRequestHandler
{
    Task<DownloadArtifactResponse?> HandleAsync(DownloadArtifactRequest request, CancellationToken cancellationToken);
}
