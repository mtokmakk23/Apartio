using Apartio.Expenses;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Apartio.Mappers;

[Mapper]
public partial class ExpenseMapper : TwoWayMapperBase<Expense, ExpenseDto>
{
    public override partial ExpenseDto Map(Expense source);
    public override partial void Map(Expense source, ExpenseDto destination);
    public override partial Expense ReverseMap(ExpenseDto source);
    public override partial void ReverseMap(ExpenseDto source, Expense destination);
}

[Mapper]
public partial class CreateOrUpdateExpenseMapper : TwoWayMapperBase<Expense, CreateOrUpdateExpense>
{
    public override partial CreateOrUpdateExpense Map(Expense source);
    public override partial void Map(Expense source, CreateOrUpdateExpense destination);
    public override partial Expense ReverseMap(CreateOrUpdateExpense source);
    public override partial void ReverseMap(CreateOrUpdateExpense source, Expense destination);
}
