namespace FileAnalysis.UseCases.Analysis;

public interface IArtifactInspector
{
    Task<InspectedArtifact> InspectAsync(Stream content, CancellationToken cancellationToken = default);
}
