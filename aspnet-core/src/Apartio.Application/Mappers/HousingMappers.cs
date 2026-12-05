using Apartio.Housings;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class HousingMapper : TwoWayMapperBase<Housing, HousingDto>
{
    public override partial HousingDto Map(Housing source);
    public override partial void Map(Housing source, HousingDto destination);
    public override partial Housing ReverseMap(HousingDto source);
    public override partial void ReverseMap(HousingDto source, Housing destination);
}

[Mapper]
public partial class CreateOrUpdateHousingMapper : TwoWayMapperBase<Housing, CreateOrUpdateHousing>
{
    public override partial CreateOrUpdateHousing Map(Housing source);
    public override partial void Map(Housing source, CreateOrUpdateHousing destination);
    public override partial Housing ReverseMap(CreateOrUpdateHousing source);
    public override partial void ReverseMap(CreateOrUpdateHousing source, Housing destination);
}

[Mapper]
public partial class HousingTypeMapper : TwoWayMapperBase<HousingType, HousingTypeDto>
{
    public override partial HousingTypeDto Map(HousingType source);
    public override partial void Map(HousingType source, HousingTypeDto destination);
    public override partial HousingType ReverseMap(HousingTypeDto source);
    public override partial void ReverseMap(HousingTypeDto source, HousingType destination);
}
