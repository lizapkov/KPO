using FileAnalysis.Models;

namespace FileAnalysis.UseCases.Analysis.Rules;

internal sealed class NoEmptySourceFileRule : IBuildRule
{
    public string Name => "No empty .cs files";
    public bool IsRequired => false;
    public bool RequiresArchive => true;

    public BuildCheck Evaluate(InspectedArtifact artifact)
    {
        var emptyFiles = new List<string>();

        foreach (var entry in artifact.Entries)
        {
            if (entry.Path.ToLower().EndsWith(".cs") && entry.Length == 0)
            {
                emptyFiles.Add(entry.Path);
            }
        }

        if (emptyFiles.Count == 0)
        {
            return new BuildCheck(Name, IsRequired, true, "No empty .cs files found");
        }

        return new BuildCheck(Name, IsRequired, false, "Empty source files: " + string.Join(", ", emptyFiles));
    }
}
