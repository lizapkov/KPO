namespace FileAnalysis.UseCases.Reports.ListSubmissionReports;

public sealed record ListSubmissionReportsResponse(
    Guid SubmissionId,
    IReadOnlyList<BuildReportDto> Reports
);

