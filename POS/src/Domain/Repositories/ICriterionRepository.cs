using POS.Domain.Models;

namespace POS.Domain.Repositories;

public interface ICriterionRepository
{
    void Add(Criterion criterion);
    Criterion? GetById(Guid id);
    IReadOnlyList<Criterion> GetAll();
}
