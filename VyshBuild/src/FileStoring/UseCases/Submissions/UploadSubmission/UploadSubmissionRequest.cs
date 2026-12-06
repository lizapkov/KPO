namespace FileStoring.UseCases.Submissions.UploadSubmission;

public sealed record UploadSubmissionRequest(
    string Student,
    string AssignmentId,
    string FileName,
    long SizeBytes,
    Stream Content
);
