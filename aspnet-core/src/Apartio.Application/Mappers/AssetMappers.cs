using Apartio.Assets;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class AssetMapper : TwoWayMapperBase<Asset, AssetDto>
{
    public override partial AssetDto Map(Asset source);
    public override partial void Map(Asset source, AssetDto destination);
    public override partial Asset ReverseMap(AssetDto source);
    public override partial void ReverseMap(AssetDto source, Asset destination);
}

[Mapper]
public partial class CreateOrUpdateAssetMapper : TwoWayMapperBase<Asset, CreateOrUpdateAssetDto>
{
    public override partial CreateOrUpdateAssetDto Map(Asset source);
    public override partial void Map(Asset source, CreateOrUpdateAssetDto destination);
    public override partial Asset ReverseMap(CreateOrUpdateAssetDto source);
    public override partial void ReverseMap(CreateOrUpdateAssetDto source, Asset destination);
}
