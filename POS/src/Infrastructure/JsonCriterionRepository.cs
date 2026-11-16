using POS.Domain.Models;
using POS.Domain.Repositories;
using POS.Infrastructure.Mappers;

namespace POS.Infrastructure;

internal sealed class JsonCriterionRepository(IDataStorage storage) : ICriterionRepository
{
    public void Add(Criterion criterion)
    {
        var database = storage.Load();
        database.Criteria.Add(CriterionMapper.ToDto(criterion));
        storage.Save(database);
    }

    public Criterion? GetById(Guid id)
    {
        var dto = storage.Load().Criteria.FirstOrDefault(crit => crit.Id == id);
        if (dto == null)
        {
            return null;
        }

        return CriterionMapper.ToDomain(dto);
    }

    public IReadOnlyList<Criterion> GetAll()
    {
        return storage.Load().Criteria.Select(CriterionMapper.ToDomain).ToList();
    }
}
