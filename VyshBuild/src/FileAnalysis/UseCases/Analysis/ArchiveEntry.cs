namespace FileAnalysis.UseCases.Analysis;

public sealed record ArchiveEntry(string Path, long Length, string? Text);
