namespace FileAnalysis.UseCases.Reports.ListAssignmentReports;

public sealed record ListAssignmentReportsResponse(
    string AssignmentId,
    int TotalCount,
    int SucceededCount,
    int FailedCount,
    IReadOnlyList<BuildReportDto> Reports
);
