namespace POS.Infrastructure.Dtos;

internal sealed record CriterionDto(Guid Id, string Title, decimal MaxScore, decimal Weight);
