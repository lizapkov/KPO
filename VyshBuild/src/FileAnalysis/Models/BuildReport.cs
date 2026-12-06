namespace FileAnalysis.Models;

public sealed class BuildReport
{
    public Guid Id { get; }
    public Guid SubmissionId { get; }
    public string AssignmentId { get; }
    public string Student { get; }
    public DateTime CreatedAtUtc { get; }
    public IReadOnlyList<BuildCheck> Checks { get; }

    public BuildReport(
        Guid id,
        Guid submissionId,
        string assignmentId,
        string student,
        DateTime createdAtUtc,
        IReadOnlyList<BuildCheck> checks)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Report ID cannot be empty", nameof(id));

        if (submissionId == Guid.Empty)
            throw new ArgumentException("Submission ID cannot be empty", nameof(submissionId));

        if (string.IsNullOrWhiteSpace(assignmentId))
            throw new ArgumentException("Assignment ID cannot be empty", nameof(assignmentId));

        if (string.IsNullOrWhiteSpace(student))
            throw new ArgumentException("Student cannot be empty", nameof(student));

        if (checks is null || checks.Count == 0)
            throw new ArgumentException("Report must contain at least one check", nameof(checks));

        Id = id;
        SubmissionId = submissionId;
        AssignmentId = assignmentId.Trim();
        Student = student.Trim();
        CreatedAtUtc = createdAtUtc;
        Checks = checks;
    }

    public BuildStatus Status
    {
        get
        {
            if (Checks.Any(c => c.IsRequired && !c.Passed))
                return BuildStatus.Failed;

            return Checks.Any(c => !c.Passed)
                ? BuildStatus.SucceededWithWarnings
                : BuildStatus.Succeeded;
        }
    }

    public bool IsSuccessful => Status != BuildStatus.Failed;
}
