namespace FileStoring.UseCases.Submissions.DownloadArtifact;

internal sealed class DownloadArtifactRequestHandler(ISubmissionRepository submissions, IArtifactStorage artifacts) : IDownloadArtifactRequestHandler
{
    public async Task<DownloadArtifactResponse?> HandleAsync(DownloadArtifactRequest request, CancellationToken cancellationToken)
    {
        var submission = await submissions.GetAsync(request.SubmissionId, cancellationToken);
         
        if (submission is null)
        {
            return null;
        }

        var stream = artifacts.OpenRead(submission.Artifact.Id);

        if (stream is null)
        {
            return null;
        }
        
        return new DownloadArtifactResponse(stream, submission.Artifact.FileName);
    }
}
