namespace POS.Infrastructure.Dtos;

internal sealed record StorageDto
{
    public List<StudentDto> Students { get; init; } = new();
    public List<CriterionDto> Criteria { get; init; } = new();
    public List<EvaluationDto> Evaluations { get; init; } = new();
}
