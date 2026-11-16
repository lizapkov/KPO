using POS.Domain.Models;

namespace POS.Tests;

public class CriterionTests
{
    [Fact]
    public void Create_WithZeroMaxScore_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Criterion("Домашнее задание N1", 0m, 0.2m));
    }

    [Fact]
    public void Create_WithZeroWeight_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Criterion("Домашки", 10m, 0m));
    }

    [Fact]
    public void Create_WithEmptyTitle_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Criterion(" ", 10m, 0.5m));
    }

    [Fact]
    public void CheckScoreIsValid_ScoreAboveMax_Throws()
    {
        var criterion = new Criterion("Домашки", 10m, 0.5m);

        Assert.Throws<ArgumentException>(() => criterion.CheckScoreIsValid(12m));
    }

    [Fact]
    public void CheckScoreIsValid_NegativeScore_Throws()
    {
        var criterion = new Criterion("Домашки", 10m, 0.5m);

        Assert.Throws<ArgumentException>(() => criterion.CheckScoreIsValid(-100000m));
    }

    [Fact]
    public void CheckScoreIsValid_ScoreInRange_DoesNotThrow()
    {
        var criterion = new Criterion("Домашки", 10m, 0.5m);

        criterion.CheckScoreIsValid(1m);
        criterion.CheckScoreIsValid(7.5m);
        criterion.CheckScoreIsValid(0m);
        criterion.CheckScoreIsValid(10m);
    }
}
