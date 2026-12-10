using MechanicDesk.Models.WorkOrderAgg;

namespace MechanicDesk.Repository.WorkOrderRepository;

public interface IWorkOrderRepository : IRepository<WorkOrder>
{
    WorkOrder GetWorkOrderFullInformationById(int id);
}
