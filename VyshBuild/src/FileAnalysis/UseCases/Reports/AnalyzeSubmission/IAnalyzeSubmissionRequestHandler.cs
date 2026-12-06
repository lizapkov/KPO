namespace FileAnalysis.UseCases.Reports.AnalyzeSubmission;

public interface IAnalyzeSubmissionRequestHandler
{
    Task<BuildReportDto?> HandleAsync(AnalyzeSubmissionRequest request, CancellationToken ct);
}
