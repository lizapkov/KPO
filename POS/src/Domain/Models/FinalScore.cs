namespace POS.Domain.Models;

public sealed record FinalScore
{
    public decimal Value { get; }

    public FinalScore(decimal value)
    {
        if (value < 0 || value > 10)
        {
            throw new ArgumentException("Итоговые балл должен быть от 0 до 10");
        }

        Value = value;
    }
}
