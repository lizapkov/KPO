using FileAnalysis.Models;

namespace FileAnalysis.UseCases.Analysis.Rules;

public interface IBuildRule
{
    string Name { get; }
    bool IsRequired { get; }
    bool RequiresArchive { get; }

    BuildCheck Evaluate(InspectedArtifact artifact);
}
