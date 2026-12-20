using Volo.Abp.Application.Services;

namespace Apartio.Housings;

public interface IHousingAppService : IApplicationService
{
	Task<List<HousingDto>> GetListAsync();
	Task<List<HousingTypeDto>> GetHousingTypeListAsync();
	Task CreateHousingAsync(CreateOrUpdateHousing prop);
	Task UpdateHousingAsync(Guid id, CreateOrUpdateHousing prop);
	Task DeleteAsync(Guid id);
	Task<HousingDto> GetAsync(Guid id);
	Task ChangeHousingAsync(Guid housingId);
	Task<HousingDto> GetSelectedHousingAsync();
	Task UpdateBlockAsync(Guid id, CreateOrUpdateBlock prop);
	Task CreateBlockAsync(CreateOrUpdateBlock prop);
	Task DeleteBlock(Guid id);
	Task<List<BlockDto>> GetBlockListAsync(GetBlockListInput? input = null);

	Task UpdateUnitAsync(Guid id, CreateOrUpdateUnit prop);
	Task CreateUnitAsync(CreateOrUpdateUnit prop);
	Task CreateBulkUnitsAsync(CreateBulkUnitsDto prop);
	Task UpdateBulkUnitsAsync(UpdateBulkUnitsDto prop);
	Task DeleteUnitAsync(Guid id);
	Task DeleteBulkUnitsAsync(DeleteBulkUnitsDto prop);
	Task<List<UnitDto>> GetUnitListAsync();
	Task<List<UnitDto>> GetUnitListByBlockIdAsync(Guid blockId);
}
