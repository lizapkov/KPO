namespace FileAnalysis.UseCases.Reports.ListSubmissionReports;

public interface IListSubmissionReportsRequestHandler
{
    Task<ListSubmissionReportsResponse> HandleAsync(ListSubmissionReportsRequest request, CancellationToken ct);
}
