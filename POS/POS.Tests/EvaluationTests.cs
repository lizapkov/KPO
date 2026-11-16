using POS.Domain.Factories;
using POS.Domain.Models;

namespace POS.Tests;


public class EvaluationTests
{
    private static Student CreateStudent()
    {
        return new Student("Маршал", "Жуков");
    }

    private static Criterion CreateCriterion()
    {
        return new Criterion("Контрольная работа", 10m, 0.6m);
    }

    [Fact]
    public void Create_ScoreAboveMax_Throws()
    {
        var student = CreateStudent();
        var criterion = CreateCriterion();

        Assert.Throws<ArgumentException>(() => new Evaluation(student, criterion, 12m));
    }

    [Fact]
    public void Create_RememberStudentAndCriterion()
    {
        var student = CreateStudent();
        var criterion = CreateCriterion();

        var evaluation = new Evaluation(student, criterion, 8m, "Супер");
        Assert.Equal(student.Id, evaluation.StudentId);
        Assert.Equal(criterion.Id, evaluation.CriterionId);
        Assert.Equal(8m, evaluation.Score);
        Assert.Equal("Супер", evaluation.Comment);
    }

    [Fact]
    public void Change_ValidScore_UpdatesScore()
    {
        var criterion = CreateCriterion();
        var evaluation = new Evaluation(CreateStudent(), criterion, 5m);

        evaluation.Change(criterion, 9m);

        Assert.Equal(9m, evaluation.Score);
    }

    [Fact]
    public void Change_ScoreAboveMax_Throws()
    {
        var criterion = CreateCriterion();
        var evaluation = new Evaluation(CreateStudent(), criterion, 5m);

        Assert.Throws<ArgumentException>(() => evaluation.Change(criterion, 11m));
    }

    [Fact]
    public void Change_ScoreAboveMax_KeepsOldScore()
    {
        var criterion = CreateCriterion();
        var evaluation = new Evaluation(CreateStudent(), criterion, 5m);

        try
        {
            evaluation.Change(criterion, 1000m);
        }
        catch (ArgumentException)
        {
        }

        Assert.Equal(5m, evaluation.Score);
    }

    [Fact]
    public void Change_OtherCriterion_Throws()
    {
        var criterion = CreateCriterion();
        var other = new Criterion("Диктант", 20m, 0.4m);
        var evaluation = new Evaluation(CreateStudent(), criterion, 5m);

        Assert.Throws<ArgumentException>(() => evaluation.Change(other, 5m));
    }

    [Fact]
    public void Factory_CriterionNotInRubric_Throws()
    {
        var factory = new EvaluationFactory();
        var student = CreateStudent();
        var criterion = CreateCriterion();
        var emptyRubric = new List<Criterion>();
        var noEvaluations = new List<Evaluation>();

        Assert.Throws<ArgumentException>(
            () => factory.Create(student, criterion.Id, emptyRubric, noEvaluations, 5m, null));
    }

    [Fact]
    public void Factory_SecondEvaluationForSameCriterion_Throws()
    {
        var factory = new EvaluationFactory();
        var student = CreateStudent();
        var criterion = CreateCriterion();
        var rubric = new List<Criterion> { criterion };
        var existing = new List<Evaluation> { new Evaluation(student, criterion, 5m) };

        Assert.Throws<ArgumentException>(
            () => factory.Create(student, criterion.Id, rubric, existing, 7m, null));
    }

    [Fact]
    public void Factory_ScoreAboveMax_Throws()
    {
        var factory = new EvaluationFactory();
        var student = CreateStudent();
        var criterion = CreateCriterion();
        var rubric = new List<Criterion> { criterion };
        var noEvaluations = new List<Evaluation>();

        Assert.Throws<ArgumentException>(
            () => factory.Create(student, criterion.Id, rubric, noEvaluations, 12m, null));
    }

    [Fact]
    public void Factory_ValidData_CreatesEvaluation()
    {
        var factory = new EvaluationFactory();
        var student = CreateStudent();
        var criterion = CreateCriterion();
        var rubric = new List<Criterion> { criterion };
        var noEvaluations = new List<Evaluation>();

        var evaluation = factory.Create(student, criterion.Id, rubric, noEvaluations, 8m, null);

        Assert.Equal(student.Id, evaluation.StudentId);
        Assert.Equal(criterion.Id, evaluation.CriterionId);
        Assert.Equal(8m, evaluation.Score);
    }
}
