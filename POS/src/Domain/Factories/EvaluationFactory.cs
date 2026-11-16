using POS.Domain.Models;

namespace POS.Domain.Factories;

public sealed class EvaluationFactory
{
    public Evaluation Create(
        Student student,
        Guid criterionId,
        IReadOnlyList<Criterion> rubric,
        IReadOnlyList<Evaluation> studentEvaluations,
        decimal score,
        string? comment)
    {
        var criterion = rubric.FirstOrDefault(c => c.Id == criterionId);

        if (criterion == null)
        {
            throw new ArgumentException("Такого критерия нет в рубрикаторе.");
        }

        bool alreadyExists = studentEvaluations.Any(e => e.CriterionId == criterionId);

        if (alreadyExists)
        {
            throw new ArgumentException("По этому критерию оценка уже выставлена. Исправьте её.");
        }

        return new Evaluation(student, criterion, score, comment);
    }
}
