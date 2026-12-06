using FileAnalysis.Models;

namespace FileAnalysis.UseCases.Analysis.Rules;

internal sealed class ValidZipRule : IBuildRule
{
    public string Name => "File is a valid zip archive";
    public bool IsRequired => true;
    public bool RequiresArchive => false;

    public BuildCheck Evaluate(InspectedArtifact artifact) =>
        new(
            Name,
            IsRequired,
            artifact.IsZip,
            artifact.IsZip
                ? $"Archive contains {artifact.Entries.Count} file(s)"
                : "File is not a valid zip archive");
}
