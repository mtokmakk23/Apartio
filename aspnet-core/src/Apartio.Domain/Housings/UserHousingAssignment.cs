using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Apartio.Housings;

/// <summary>
/// Defines which part of the property a user may manage or view:
/// the whole housing (site), one block, or one unit.
/// The role (System Admin, Site Manager, ...) is stored in ABP identity roles.
/// </summary>
public class UserHousingAssignment : AuditedAggregateRoot<Guid>, ISoftDelete
{
    public Guid UserId { get; private set; }
    public Guid HousingId { get; private set; }
    public Guid? BlockId { get; private set; }
    public Guid? UnitId { get; private set; }
    public bool IsDeleted { get; set; }

    protected UserHousingAssignment()
    {
    }

    public UserHousingAssignment(Guid id, Guid userId, Guid housingId, Guid? blockId = null, Guid? unitId = null)
        : base(id)
    {
        UserId = userId;
        HousingId = housingId;
        BlockId = blockId;
        UnitId = unitId;
    }
}
