using FileAnalysis.Models;

namespace FileAnalysis.UseCases.Analysis.Rules;

internal sealed class ProjectFileRule : IBuildRule
{
    public string Name => "Project file (.sln / .csproj) exists";
    public bool IsRequired => true;
    public bool RequiresArchive => true;

    public BuildCheck Evaluate(InspectedArtifact artifact)
    {
        foreach (var entry in artifact.Entries)
        {
            var path = entry.Path.ToLower();

            if (path.EndsWith(".sln") || path.EndsWith(".slnx") || path.EndsWith(".csproj"))
            {
                return new BuildCheck(Name, IsRequired, true, $"Found: {entry.Path}");
            }
        }

        return new BuildCheck(Name, IsRequired, false, "No .sln or .csproj file found in the archive");
    }
}
