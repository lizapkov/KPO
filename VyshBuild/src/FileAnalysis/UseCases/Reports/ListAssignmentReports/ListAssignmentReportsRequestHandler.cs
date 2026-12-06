namespace FileAnalysis.UseCases.Reports.ListAssignmentReports;

internal sealed class ListAssignmentReportsRequestHandler(IBuildReportRepository reports)
    : IListAssignmentReportsRequestHandler
{
    public async Task<ListAssignmentReportsResponse> HandleAsync(
        ListAssignmentReportsRequest request,
        CancellationToken ct)
    {
        var list = await reports.ListByAssignmentAsync(request.AssignmentId, ct);
        var dtos = list
            .GroupBy(r => r.SubmissionId)
            .Select(g => g.OrderByDescending(r => r.CreatedAtUtc).First().ToDto())
            .ToList();

        return new ListAssignmentReportsResponse(
            request.AssignmentId,
            dtos.Count,
            dtos.Count(r => r.IsSuccessful),
            dtos.Count(r => !r.IsSuccessful),
            dtos);
    }
}

