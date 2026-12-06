namespace FileAnalysis.UseCases.Reports.AnalyzeSubmission;

public sealed record AnalyzeSubmissionRequest(
    Guid SubmissionId,
    string AssignmentId,
    string Student
);
