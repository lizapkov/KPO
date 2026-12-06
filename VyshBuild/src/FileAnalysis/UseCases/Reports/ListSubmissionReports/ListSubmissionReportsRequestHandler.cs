namespace FileAnalysis.UseCases.Reports.ListSubmissionReports;

internal sealed class ListSubmissionReportsRequestHandler(IBuildReportRepository reports)
    : IListSubmissionReportsRequestHandler
{
    public async Task<ListSubmissionReportsResponse> HandleAsync(
        ListSubmissionReportsRequest request,
        CancellationToken ct)
    {
        var list = await reports.ListBySubmissionAsync(request.SubmissionId, ct);

        return new ListSubmissionReportsResponse(
            request.SubmissionId,
            list.Select(r => r.ToDto()).ToList());
    }
}
