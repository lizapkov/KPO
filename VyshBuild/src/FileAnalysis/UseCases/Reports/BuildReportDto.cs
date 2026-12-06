namespace FileAnalysis.UseCases.Reports;

public sealed record BuildReportDto(
    Guid ReportId,
    Guid SubmissionId,
    string AssignmentId,
    string Student,
    string Status,
    bool IsSuccessful,
    DateTime CreatedAtUtc,
    IReadOnlyList<BuildCheckDto> Checks
);
