namespace FileAnalysis.UseCases;

public interface IFileStoringClient
{
    Task<Stream?> DownloadArtifactAsync(Guid submissionId, CancellationToken cancellationToken);
}
