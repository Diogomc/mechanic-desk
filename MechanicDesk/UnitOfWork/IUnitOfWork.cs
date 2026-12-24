using MechanicDesk.Repository.CarRepository;
using MechanicDesk.Repository.ClientRepository;
using MechanicDesk.Repository.WorkOrderPartsRepository;
using MechanicDesk.Repository.WorkOrderRepository;

namespace MechanicDesk.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IClientRepository Clients { get; }
    ICarRepository Cars { get; }
    IWorkOrderRepository WorkOrders { get; }
    IWorkOrderPartsRepository WorkOrderParts { get; }
    void Commit();
}
