using MechanicDesk.DataBase;
using MechanicDesk.Models.WorkOrderAgg;

namespace MechanicDesk.Repository.WorkOrderPartsRepository;

public class WorkOrderPartsRepository : Repository<WorkOrderParts>, IWorkOrderPartsRepository
{
    public WorkOrderPartsRepository(AppDbContext context) : base(context)
    {

    }
}
