namespace POS.Infrastructure.Dtos;

internal sealed record EvaluationDto(Guid Id, Guid StudentId, Guid CriterionId, decimal Score, string? Comment, DateTime Date);
