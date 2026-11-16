using POS.Domain.Models;


namespace POS.Domain.Services;

public sealed class OnlyWithMarksStrategy : IFinalScoreStrategy
{
    public string Name => "Только по оцененным";
    public string Description => "учитываются только критерии с оценкой";

    public FinalScore Calculate(IReadOnlyList<Criterion> criteria, IReadOnlyList<Evaluation> evaluations)
    {
        decimal evaluatedWeight = 0;
        decimal weightedSum = 0;

        foreach (var criterion in criteria)
        {
            var evaluation = evaluations.FirstOrDefault(eval => eval.CriterionId == criterion.Id);

            if (evaluation == null)
            {
                continue;
            }

            evaluatedWeight += criterion.Weight;
            weightedSum += evaluation.Score / criterion.MaxScore * criterion.Weight;

        }

        if (evaluatedWeight == 0)
        {
            return new FinalScore(0);
        }

        decimal result = weightedSum / evaluatedWeight * 10;
        return new FinalScore(Math.Round(result, 2));
    }
}
