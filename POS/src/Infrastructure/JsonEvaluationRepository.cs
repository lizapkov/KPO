using POS.Domain.Models;
using POS.Domain.Repositories;
using POS.Infrastructure.Mappers;

namespace POS.Infrastructure;

internal sealed class JsonEvaluationRepository(IDataStorage storage) : IEvaluationRepository
{
    public void Add(Evaluation evaluation)
    {
        var database = storage.Load();
        database.Evaluations.Add(EvaluationMapper.ToDto(evaluation));
        storage.Save(database);
    }

    public void Update(Evaluation evaluation)
    {
        var database = storage.Load();
        int index = database.Evaluations.FindIndex(eval => eval.Id == evaluation.Id);

        if (index >= 0)
        {
            database.Evaluations[index] = EvaluationMapper.ToDto(evaluation);
            storage.Save(database);
        }
    }

    public Evaluation? GetById(Guid id)
    {
        var dto = storage.Load().Evaluations.FirstOrDefault(eval => eval.Id == id);
        if (dto == null)
        {
            return null;
        }

        return EvaluationMapper.ToDomain(dto);
    }

    public void Remove(Guid id)
    {
        var database = storage.Load();
        database.Evaluations.RemoveAll(eval => eval.Id == id);
        storage.Save(database);
    }


    public IReadOnlyList<Evaluation> GetByStudent(Guid studentId)
    {
        return storage.Load().Evaluations.Where(e => e.StudentId == studentId)
        .Select(EvaluationMapper.ToDomain).ToList();
    }

}
