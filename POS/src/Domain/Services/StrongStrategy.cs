using POS.Domain.Models;

namespace POS.Domain.Services;

public sealed class StrongStrategy : IFinalScoreStrategy
{
    public string Name => "Строгое";

    public string Description => "Критерий без выставленной оценки считается как оценка 0 за него";

    public FinalScore Calculate(IReadOnlyList<Criterion> criteria, IReadOnlyList<Evaluation> evaluations)
    {
        decimal totalWeight = criteria.Sum(crit => crit.Weight);
        decimal weightedSum = 0;

        foreach (var criterion in criteria)
        {
            var evaluation = evaluations.FirstOrDefault(eval => eval.CriterionId == criterion.Id);

            if (evaluation == null)
            {
                continue;
            }

            weightedSum += evaluation.Score / criterion.MaxScore * criterion.Weight;
        }

        decimal result = weightedSum / totalWeight * 10;

        return new FinalScore(Math.Round(result, 2));
    }
}
