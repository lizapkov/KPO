using FileAnalysis.Models;

namespace FileAnalysis.UseCases.Reports;

internal static class BuildReportMapper
{
    public static BuildReportDto ToDto(this BuildReport report) =>
        new(
            report.Id,
            report.SubmissionId,
            report.AssignmentId,
            report.Student,
            report.Status.ToString(),
            report.IsSuccessful,
            report.CreatedAtUtc,
            report.Checks.Select(c => new BuildCheckDto(c.Name, c.Passed, c.Message)).ToList());
}
