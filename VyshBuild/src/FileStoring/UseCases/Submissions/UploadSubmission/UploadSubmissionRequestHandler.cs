using FileStoring.Models;

namespace FileStoring.UseCases.Submissions.UploadSubmission;

internal sealed class UploadSubmissionRequestHandler(ISubmissionRepository submissions, IArtifactStorage artifacts)
    : IUploadSubmissionRequestHandler
{
    public async Task<SubmissionDto> HandleAsync(UploadSubmissionRequest request, CancellationToken cancellationToken)
    {
        var submission = new Submission(
            Guid.NewGuid(),
            request.Student,
            request.AssignmentId,
            DateTime.UtcNow,
            new Artifact(Guid.NewGuid(), request.FileName, request.SizeBytes));

        await artifacts.SaveAsync(submission.Artifact.Id, request.Content, cancellationToken);
        await submissions.AddAsync(submission, cancellationToken);

        return submission.ToDto();
    }
}
