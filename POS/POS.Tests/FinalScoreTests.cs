using POS.Domain.Models;
using POS.Domain.Services;

namespace POS.Tests;

public class FinalScoreTests
{
    private readonly Student _student = new Student("Иван", "Петров");
    private readonly Criterion _homework = new Criterion("Домашки", 10m, 0.6m);
    private readonly Criterion _exam = new Criterion("Контрольная", 20m, 0.4m);

    private List<Criterion> Rubric()
    {
        return new List<Criterion> { _homework, _exam };
    }

    [Fact]
    public void FinalScore_AboveTen_Throws()
    {
        Assert.Throws<ArgumentException>(() => new FinalScore(10.5m));
    }

    [Fact]
    public void FinalScore_Negative_Throws()
    {
        Assert.Throws<ArgumentException>(() => new FinalScore(-1m));
    }

    [Fact]
    public void FinalScore_SameValue_AreEqual()
    {
        Assert.Equal(new FinalScore(6m), new FinalScore(6m));
    }

    [Fact]
    public void Calculator_EmptyRubric_Throws()
    {
        var calculator = new FinalScoreCalculator();
        var noCriteria = new List<Criterion>();
        var noEvaluations = new List<Evaluation>();

        Assert.Throws<ArgumentException>(
            () => calculator.Calculate(noCriteria, noEvaluations, new StrongStrategy()));
    }

    [Fact]
    public void Calculator_AllCriteriaEvaluated_ReturnsWeightedScore()
    {
        var calculator = new FinalScoreCalculator();
        var evaluations = new List<Evaluation>
        {
            new Evaluation(_student, _homework, 8m),
            new Evaluation(_student, _exam, 10m)
        };

        var result = calculator.Calculate(Rubric(), evaluations, new StrongStrategy());

        Assert.Equal(6.8m, result.Value);
    }

    [Fact]
    public void Calculator_AllMaxScores_ReturnsTen()
    {
        var calculator = new FinalScoreCalculator();
        var evaluations = new List<Evaluation>
        {
            new Evaluation(_student, _homework, 10m),
            new Evaluation(_student, _exam, 20m)
        };

        var result = calculator.Calculate(Rubric(), evaluations, new StrongStrategy());

        Assert.Equal(10m, result.Value);
    }

    [Fact]
    public void Strong_OneCriterionWithoutEvaluation_CountsItAsZero()
    {
        var strategy = new StrongStrategy();
        var evaluations = new List<Evaluation> { new Evaluation(_student, _homework, 8m) };

        var result = strategy.Calculate(Rubric(), evaluations);

        Assert.Equal(4.8m, result.Value);
    }

    [Fact]
    public void OnlyWithMarks_OneCriterionWithoutEvaluation_IgnoresIt()
    {
        var strategy = new OnlyWithMarksStrategy();
        var evaluations = new List<Evaluation> { new Evaluation(_student, _homework, 8m) };

        var result = strategy.Calculate(Rubric(), evaluations);

        Assert.Equal(8m, result.Value);
    }

    [Fact]
    public void Strong_NoEvaluations_ReturnsZero()
    {
        var strategy = new StrongStrategy();
        var noEvaluations = new List<Evaluation>();

        var result = strategy.Calculate(Rubric(), noEvaluations);

        Assert.Equal(0m, result.Value);
    }

    [Fact]
    public void OnlyWithMarks_NoEvaluations_ReturnsZero()
    {
        var strategy = new OnlyWithMarksStrategy();
        var noEvaluations = new List<Evaluation>();

        var result = strategy.Calculate(Rubric(), noEvaluations);

        Assert.Equal(0m, result.Value);
    }
}
