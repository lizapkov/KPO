namespace FileStoring.UseCases.Submissions.UploadSubmission;

public interface IUploadSubmissionRequestHandler
{
    Task<SubmissionDto> HandleAsync(UploadSubmissionRequest request, CancellationToken cancellationToken);
}
