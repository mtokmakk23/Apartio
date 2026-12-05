using System;
using Apartio.FloorResidents;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class FloorResidentMapper : TwoWayMapperBase<FloorResident, FloorResidentDto>
{
    public override partial FloorResidentDto Map(FloorResident source);
    public override partial void Map(FloorResident source, FloorResidentDto destination);
    public override partial FloorResident ReverseMap(FloorResidentDto source);
    public override partial void ReverseMap(FloorResidentDto source, FloorResident destination);

    // FloorResident has no parameterless constructor; create via the public constructor.
    [ObjectFactory]
    private static FloorResident CreateFloorResident() => new(Guid.Empty, "-", "-", null, null, false, null);
}

[Mapper]
public partial class CreateOrUpdateFloorResidentMapper : TwoWayMapperBase<FloorResident, CreateOrUpdateFloorResident>
{
    public override partial CreateOrUpdateFloorResident Map(FloorResident source);
    public override partial void Map(FloorResident source, CreateOrUpdateFloorResident destination);
    public override partial FloorResident ReverseMap(CreateOrUpdateFloorResident source);
    public override partial void ReverseMap(CreateOrUpdateFloorResident source, FloorResident destination);

    // FloorResident has no parameterless constructor; create via the public constructor.
    [ObjectFactory]
    private static FloorResident CreateFloorResident() => new(Guid.Empty, "-", "-", null, null, false, null);
}
