namespace FileStoring.UseCases.Submissions.GetSubmission;

public interface IGetSubmissionRequestHandler
{
    Task<SubmissionDto?> HandleAsync(GetSubmissionRequest request, CancellationToken cancellationToken);
}
