using FileAnalysis.Models;

namespace FileAnalysis.UseCases.Analysis;

public interface IBuildAnalyzer
{
    IReadOnlyList<BuildCheck> Analyze(InspectedArtifact artifact);
}
