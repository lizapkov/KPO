namespace ApiGateway.Models;

public sealed record SubmissionResponse(
    Guid SubmissionId,
    Guid ArtifactId,
    string Student,
    string AssignmentId,
    string FileName,
    long SizeBytes,
    DateTime SubmittedAtUtc);

public sealed record BuildCheckResponse(string Name, bool Passed, string Message);

public sealed record BuildReportResponse(
    Guid ReportId,
    Guid SubmissionId,
    string AssignmentId,
    string Student,
    string Status,
    bool IsSuccessful,
    DateTime CreatedAtUtc,
    IReadOnlyList<BuildCheckResponse> Checks);

public sealed record AssignmentReportsResponse(
    string AssignmentId,
    int TotalCount,
    int SucceededCount,
    int FailedCount,
    IReadOnlyList<BuildReportResponse> Reports);

public sealed record SubmissionReportsResponse(
    Guid SubmissionId,
    IReadOnlyList<BuildReportResponse> Reports);

public sealed record SubmitResponse(
    SubmissionResponse Submission,
    BuildReportResponse? Report,
    string? Warning);
