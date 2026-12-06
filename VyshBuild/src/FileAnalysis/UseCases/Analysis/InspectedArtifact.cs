namespace FileAnalysis.UseCases.Analysis;


public sealed record InspectedArtifact(
    long SizeBytes,
    bool IsZip,
    IReadOnlyList<ArchiveEntry> Entries
);
