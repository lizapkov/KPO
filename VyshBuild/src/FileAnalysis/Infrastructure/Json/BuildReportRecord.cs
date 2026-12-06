using FileAnalysis.Models;

namespace FileAnalysis.Infrastructure.Json;

internal sealed record BuildReportRecord(
    Guid Id,
    Guid SubmissionId,
    string AssignmentId,
    string Student,
    DateTime CreatedAtUtc,
    List<BuildCheckRecord> Checks)
{
    public static BuildReportRecord FromEntity(BuildReport report) =>
        new(
            report.Id,
            report.SubmissionId,
            report.AssignmentId,
            report.Student,
            report.CreatedAtUtc,
            report.Checks.Select(c => new BuildCheckRecord(c.Name, c.IsRequired, c.Passed, c.Message)).ToList());

    public BuildReport ToEntity() =>
        new(
            Id,
            SubmissionId,
            AssignmentId,
            Student,
            CreatedAtUtc,
            Checks.Select(c => new BuildCheck(c.Name, c.IsRequired, c.Passed, c.Message)).ToList());
}
