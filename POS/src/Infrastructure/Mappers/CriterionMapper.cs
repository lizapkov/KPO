using POS.Domain.Models;
using POS.Infrastructure.Dtos;

namespace POS.Infrastructure.Mappers;

internal static class CriterionMapper
{
    internal static CriterionDto ToDto(Criterion criterion)
    {
        return new CriterionDto(criterion.Id, criterion.Title, criterion.MaxScore, criterion.Weight);
    }

    internal static Criterion ToDomain(CriterionDto dto)
    {
        return new Criterion(dto.Id, dto.Title, dto.MaxScore, dto.Weight);
    }
}
