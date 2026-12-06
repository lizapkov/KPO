using FileStoring.Models;

namespace FileStoring.UseCases.Submissions;

internal static class SubmissionMapper
{
    public static SubmissionDto ToDto(this Submission submission) =>
        new(
            submission.Id,
            submission.Artifact.Id,
            submission.Student,
            submission.AssignmentId,
            submission.Artifact.FileName,
            submission.Artifact.SizeBytes,
            submission.SubmittedAtUtc);
}
