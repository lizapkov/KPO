namespace FileAnalysis.UseCases.Reports.ListAssignmentReports;

public interface IListAssignmentReportsRequestHandler
{
    Task<ListAssignmentReportsResponse> HandleAsync(ListAssignmentReportsRequest request, CancellationToken ct);
}
