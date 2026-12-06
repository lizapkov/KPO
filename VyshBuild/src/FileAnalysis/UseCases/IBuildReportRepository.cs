using FileAnalysis.Models;

namespace FileAnalysis.UseCases;

public interface IBuildReportRepository
{
    Task AddAsync(BuildReport report, CancellationToken cancellationToken);

    Task<IReadOnlyList<BuildReport>> ListByAssignmentAsync(string assignmentId, CancellationToken cancellationToken);

    Task<IReadOnlyList<BuildReport>> ListBySubmissionAsync(Guid submissionId, CancellationToken cancellationToken);
}
