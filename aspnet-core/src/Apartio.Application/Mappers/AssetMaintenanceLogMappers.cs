using Apartio.Assets;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class AssetMaintenanceLogMapper : TwoWayMapperBase<AssetMaintenanceLog, AssetMaintenanceLogDto>
{
    public override partial AssetMaintenanceLogDto Map(AssetMaintenanceLog source);
    public override partial void Map(AssetMaintenanceLog source, AssetMaintenanceLogDto destination);
    public override partial AssetMaintenanceLog ReverseMap(AssetMaintenanceLogDto source);
    public override partial void ReverseMap(AssetMaintenanceLogDto source, AssetMaintenanceLog destination);
}

[Mapper]
public partial class CreateOrUpdateMaintenanceLogMapper : TwoWayMapperBase<AssetMaintenanceLog, CreateOrUpdateMaintenanceLogDto>
{
    public override partial CreateOrUpdateMaintenanceLogDto Map(AssetMaintenanceLog source);
    public override partial void Map(AssetMaintenanceLog source, CreateOrUpdateMaintenanceLogDto destination);
    public override partial AssetMaintenanceLog ReverseMap(CreateOrUpdateMaintenanceLogDto source);
    public override partial void ReverseMap(CreateOrUpdateMaintenanceLogDto source, AssetMaintenanceLog destination);
}
