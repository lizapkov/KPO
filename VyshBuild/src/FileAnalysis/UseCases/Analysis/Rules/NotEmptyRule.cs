using FileAnalysis.Models;

namespace FileAnalysis.UseCases.Analysis.Rules;

internal sealed class NotEmptyRule : IBuildRule
{
    public string Name => "File is not empty";
    public bool IsRequired => true;
    public bool RequiresArchive => false;

    public BuildCheck Evaluate(InspectedArtifact artifact)
    {
        var passed = artifact.SizeBytes > 0;

        return new BuildCheck(
            Name,
            IsRequired,
            passed,
            passed ? $"File size: {artifact.SizeBytes} bytes" : "File is empty (0 bytes)");
    }
}
