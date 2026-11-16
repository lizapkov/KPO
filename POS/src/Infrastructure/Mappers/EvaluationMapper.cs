using POS.Domain.Models;
using POS.Infrastructure.Dtos;

namespace POS.Infrastructure.Mappers;

internal static class EvaluationMapper
{
    internal static EvaluationDto ToDto(Evaluation evaluation)
    {
        return new EvaluationDto(evaluation.Id, evaluation.StudentId,
         evaluation.CriterionId, evaluation.Score, evaluation.Comment, evaluation.Date);
    }

    internal static Evaluation ToDomain(EvaluationDto dto)
    {
        return new Evaluation(dto.Id, dto.StudentId, dto.CriterionId, dto.Score, dto.Comment, dto.Date);
    }
}
