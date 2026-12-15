using System;
using Volo.Abp.Application.Dtos;

namespace Apartio.Housings;

public class UserHousingAssignmentDto : EntityDto<Guid>
{
    public Guid UserId { get; init; }
    public Guid HousingId { get; init; }
    public Guid? BlockId { get; init; }
    public Guid? UnitId { get; init; }
}

public record CreateUserHousingAssignmentDto
{
    public Guid UserId { get; init; }
    public Guid HousingId { get; init; }
    public Guid? BlockId { get; init; }
    public Guid? UnitId { get; init; }
}
