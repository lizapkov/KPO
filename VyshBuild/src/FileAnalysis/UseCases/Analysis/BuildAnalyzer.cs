using FileAnalysis.Models;
using FileAnalysis.UseCases.Analysis.Rules;

namespace FileAnalysis.UseCases.Analysis;

internal sealed class BuildAnalyzer(IEnumerable<IBuildRule> rules) : IBuildAnalyzer
{
    public IReadOnlyList<BuildCheck> Analyze(InspectedArtifact artifact)
    {
        var checks = new List<BuildCheck>();

        foreach (var rule in rules)
        {
            if (rule.RequiresArchive && !artifact.IsZip)
            {
                checks.Add(new BuildCheck(rule.Name, rule.IsRequired, false, "Skipped: the file is not a valid zip archive"));
            }
            else
            {
                checks.Add(rule.Evaluate(artifact));
            }
        }

        return checks;
    }
}
