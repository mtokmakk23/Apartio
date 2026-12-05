using Apartio.Housings;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class CircleMapper : TwoWayMapperBase<Circle, CircleDto>
{
    public override partial CircleDto Map(Circle source);
    public override partial void Map(Circle source, CircleDto destination);
    public override partial Circle ReverseMap(CircleDto source);
    public override partial void ReverseMap(CircleDto source, Circle destination);
}

[Mapper]
public partial class CreateOrUpdateCircleMapper : TwoWayMapperBase<Circle, CreateOrUpdateCircle>
{
    public override partial CreateOrUpdateCircle Map(Circle source);
    public override partial void Map(Circle source, CreateOrUpdateCircle destination);
    public override partial Circle ReverseMap(CreateOrUpdateCircle source);
    public override partial void ReverseMap(CreateOrUpdateCircle source, Circle destination);
}
