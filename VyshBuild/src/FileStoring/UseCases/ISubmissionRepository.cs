using FileStoring.Models;

namespace FileStoring.UseCases;

public interface ISubmissionRepository
{
    Task AddAsync(Submission submission, CancellationToken cancellationToken);

    Task <Submission?> GetAsync(Guid id, CancellationToken cancellationToken);

}
