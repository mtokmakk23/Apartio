using Apartio.Housings;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class UnitMapper : TwoWayMapperBase<Unit, UnitDto>
{
    public override partial UnitDto Map(Unit source);
    public override partial void Map(Unit source, UnitDto destination);
    public override partial Unit ReverseMap(UnitDto source);
    public override partial void ReverseMap(UnitDto source, Unit destination);
}

[Mapper]
public partial class CreateOrUpdateUnitMapper : TwoWayMapperBase<Unit, CreateOrUpdateUnit>
{
    public override partial CreateOrUpdateUnit Map(Unit source);
    public override partial void Map(Unit source, CreateOrUpdateUnit destination);
    public override partial Unit ReverseMap(CreateOrUpdateUnit source);
    public override partial void ReverseMap(CreateOrUpdateUnit source, Unit destination);
}
