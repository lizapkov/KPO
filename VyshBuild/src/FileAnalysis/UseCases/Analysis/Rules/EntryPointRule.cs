using FileAnalysis.Models;

namespace FileAnalysis.UseCases.Analysis.Rules;

internal sealed class EntryPointRule : IBuildRule
{
    public string Name => "Entry point exists";
    public bool IsRequired => true;
    public bool RequiresArchive => true;

    public BuildCheck Evaluate(InspectedArtifact artifact)
    {
        foreach (var entry in artifact.Entries)
        {
            if (Path.GetFileName(entry.Path).ToLower() == "program.cs")
            {
                return new BuildCheck(Name, IsRequired, true, $"Found {entry.Path}");
            }
        }

        foreach (var entry in artifact.Entries)
        {
            if (entry.Text != null && HasMainMethod(entry.Text))
            {
                return new BuildCheck(Name, IsRequired, true, $"Main method found in {entry.Path}");
            }
        }

        return new BuildCheck(Name, IsRequired, false, "Neither Program.cs nor a Main method was found");
    }

    private static bool HasMainMethod(string text)
    {
        return text.Contains("static void Main")
            || text.Contains("static int Main")
            || text.Contains("static async Task Main");
    }
}
