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

        public WorkOrder GetWorkOrderFullInformationById(int id)
        {
            return _context.WorkOrders
                 .Include(wo => wo.Client)
                .Include(wo => wo.Car)
                .AsNoTracking()
                .FirstOrDefault(wo => wo.Id == id);
        }
    }
}
