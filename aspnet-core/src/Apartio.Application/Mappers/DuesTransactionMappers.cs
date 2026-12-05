using Apartio.DuesTransactions;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class DuesTransactionMapper : TwoWayMapperBase<DuesTransaction, DuesTransactionDto>
{
    public override partial DuesTransactionDto Map(DuesTransaction source);
    public override partial void Map(DuesTransaction source, DuesTransactionDto destination);
    public override partial DuesTransaction ReverseMap(DuesTransactionDto source);
    public override partial void ReverseMap(DuesTransactionDto source, DuesTransaction destination);
}

[Mapper]
public partial class CreateOrUpdateDuesTransactionMapper : TwoWayMapperBase<DuesTransaction, CreateOrUpdateDuesTransaction>
{
    public override partial CreateOrUpdateDuesTransaction Map(DuesTransaction source);
    public override partial void Map(DuesTransaction source, CreateOrUpdateDuesTransaction destination);
    public override partial DuesTransaction ReverseMap(CreateOrUpdateDuesTransaction source);
    public override partial void ReverseMap(CreateOrUpdateDuesTransaction source, DuesTransaction destination);
}
