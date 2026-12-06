namespace FileStoring.UseCases.Submissions;

public sealed record SubmissionDto(
    Guid SubmissionId,
    Guid ArtifactId,
    string Student,
    string AssignmentId,
    string FileName,
    long SizeBytes,
    DateTime SubmittedAtUtc
);
