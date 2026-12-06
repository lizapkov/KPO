namespace FileStoring.UseCases.Submissions.DownloadArtifact;

public sealed record DownloadArtifactResponse(Stream Content, string FileName);
