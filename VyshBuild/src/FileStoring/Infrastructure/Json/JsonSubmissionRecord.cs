using FileStoring.Models;

namespace FileStoring.Infrastructure.Json;

internal sealed record SubmissionRecord(
    Guid Id,
    string Student,
    string AssignmentId,
    DateTime SubmittedAtUtc,
    Guid ArtifactId,
    string FileName,
    long SizeBytes)
{
    public static SubmissionRecord FromEntity(Submission submission) =>
        new(
            submission.Id,
            submission.Student,
            submission.AssignmentId,
            submission.SubmittedAtUtc,
            submission.Artifact.Id,
            submission.Artifact.FileName,
            submission.Artifact.SizeBytes);

    public Submission ToEntity() =>
        new(Id, Student, AssignmentId, SubmittedAtUtc, new Artifact(ArtifactId, FileName, SizeBytes));
}
