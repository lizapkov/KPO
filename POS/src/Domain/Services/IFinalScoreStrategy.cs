using POS.Domain.Models;

namespace POS.Domain.Services;

public interface IFinalScoreStrategy
{
    string Name { get; }
    string Description { get; }

    FinalScore Calculate(IReadOnlyList<Criterion> criteria, IReadOnlyList<Evaluation> evaluations);
}
