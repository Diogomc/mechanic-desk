using MechanicDesk.DataBase;
using MechanicDesk.Models.WorkOrderAgg;
using Microsoft.EntityFrameworkCore;

namespace MechanicDesk.Repository.WorkOrderRepository
{
    public class WorkOrderRepository : Repository<WorkOrder>, IWorkOrderRepository
    {
        public WorkOrderRepository(AppDbContext context) : base(context)
        {
            
        }

        public IEnumerable<WorkOrder> GetWorkOrderByClientId(int clientId)
        {
            return _context.WorkOrders.Where(w => w.ClientId == clientId).ToList();
        }

        public WorkOrder? GetWorkOrderFullInformationById(int id)
        {
            return _context.WorkOrders
                 .Include(wo => wo.Client)
                .Include(wo => wo.Car)
                .Include(wo => wo.WorkOrderServices)
                .Include(wo => wo.WorkOrderParts)
                .AsNoTracking()
                .FirstOrDefault(wo => wo.Id == id);
        }
    }
}
