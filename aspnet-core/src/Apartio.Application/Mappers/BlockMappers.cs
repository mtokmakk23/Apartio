using System;
using Apartio.Housings;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class BlockMapper : TwoWayMapperBase<Block, BlockDto>
{
    public override partial BlockDto Map(Block source);
    public override partial void Map(Block source, BlockDto destination);
    public override partial Block ReverseMap(BlockDto source);
    public override partial void ReverseMap(BlockDto source, Block destination);
}

[Mapper]
public partial class CreateOrUpdateBlockMapper : TwoWayMapperBase<Block, CreateOrUpdateBlock>
{
    public override partial CreateOrUpdateBlock Map(Block source);
    public override partial void Map(Block source, CreateOrUpdateBlock destination);
    public override partial Block ReverseMap(CreateOrUpdateBlock source);
    public override partial void ReverseMap(CreateOrUpdateBlock source, Block destination);

    // Block's parameterless constructor is protected (EF Core only); create via the public constructor.
    // Mapperly then assigns the mapped properties through their public setters.
    [ObjectFactory]
    private static Block CreateBlock() => new(Guid.Empty, "-");
}
