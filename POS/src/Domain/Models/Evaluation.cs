namespace POS.Domain.Models;

public sealed class Evaluation
{
    public Guid Id { get; }
    public Guid StudentId { get; }
    public Guid CriterionId { get; }
    public decimal Score { get; private set; }
    public string? Comment { get; private set; }
    public DateTime Date { get; private set; }

    public Evaluation(Student student, Criterion criterion, decimal score, string? comment = null)
    {
        criterion.CheckScoreIsValid(score);

        Id = Guid.NewGuid();
        StudentId = student.Id;
        CriterionId = criterion.Id;
        Score = score;
        Comment = comment;
        Date = DateTime.Now;

    }

    public Evaluation(Guid id, Guid studentId, Guid criterionId, decimal score, string? comment, DateTime date)
    {
        Id = id;
        StudentId = studentId;
        CriterionId = criterionId;
        Score = score;
        Comment = comment;
        Date = date;
    }

    public void Change(Criterion criterion, decimal newScore, string? comment = null)
    {
        if (criterion.Id != CriterionId)
        {
            throw new ArgumentException("Нельзя поменять критерий у уже существующей оценки."); 
        }

        criterion.CheckScoreIsValid(newScore);

        Score = newScore;
        Comment = comment;
        Date = DateTime.Now;
    }
}
