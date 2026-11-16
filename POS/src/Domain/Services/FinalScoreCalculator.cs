using POS.Domain.Models;


namespace POS.Domain.Services;

public sealed class FinalScoreCalculator
{
    public FinalScore Calculate(IReadOnlyList<Criterion> criteria, IReadOnlyList<Evaluation> evaluations, IFinalScoreStrategy strategy)
    {
        if (criteria.Count == 0)
        {
            throw new ArgumentException("Рубрикатор пуст: нет критериев для подсчета.");
        }

        return strategy.Calculate(criteria, evaluations);
    }
}
