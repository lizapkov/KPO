using POS.Domain.Models;

namespace POS.Domain.Repositories;

public interface IEvaluationRepository
{
    void Add(Evaluation evaluation);
    void Update(Evaluation evaluation);
    void Remove(Guid id);
    Evaluation? GetById(Guid id);
    IReadOnlyList<Evaluation> GetByStudent(Guid studentId);
}
