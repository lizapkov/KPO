namespace FileStoring.UseCases.Submissions.GetSubmission;

internal sealed class GetSubmissionRequestHandler(ISubmissionRepository submissions) : IGetSubmissionRequestHandler
{
    public async Task<SubmissionDto?> HandleAsync(GetSubmissionRequest request, CancellationToken cancellationToken)
    {
        var submission = await submissions.GetAsync(request.SubmissionId, cancellationToken);

        return submission?.ToDto();
    }
}
