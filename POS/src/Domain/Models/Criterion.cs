namespace POS.Domain.Models;

public sealed class Criterion
{
    public Guid Id { get; }
    public string Title { get; }
    public decimal MaxScore { get; }
    public decimal Weight { get; }


    public Criterion(string title, decimal maxScore, decimal weight): this(Guid.NewGuid(), title, maxScore, weight)
    {
    }
    
    public Criterion(Guid id, string title, decimal maxScore, decimal weight)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название критерия не может быть пустым.");
        }

        if (maxScore <= 0)
        {
            throw new ArgumentException("Максимальный возможный балл должен быть больше нуля.");
        }

        if (weight <= 0)
        {
            throw new ArgumentException("Вес должен быть больше нуля.");
        }

        Id = id;
        Title = title.Trim();
        MaxScore = maxScore;
        Weight = weight;
    }

    public void CheckScoreIsValid(decimal score)
    {
        if (score < 0 || score > MaxScore)
        {
            throw new ArgumentException($"Балл {score} вне диапазона критерия {Title}: от 0 до {MaxScore}.");
        }
    }
}
