using MechanicDesk.DTOs.WorkOrderDTO;
using MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderPartsDTO;
using MechanicDesk.Mappers.WorkOrderMappers;
using MechanicDesk.Mappers.WorkOrderPartsMappers;
using MechanicDesk.Models;
using MechanicDesk.Models.WorkOrderAgg;
using MechanicDesk.Services.Interfaces;
using MechanicDesk.UnitOfWork;

namespace MechanicDesk.Services;

public class WorkOrderService : IWorkOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public WorkOrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public IEnumerable<GetWorkOrderDTO> GetAllWorkOrders()
    {
        return _unitOfWork.WorkOrders.GetAll().ToWorkOrderList();
    }

    public GetWorkOrderDTO GetById(int id)
    {

        var workOrder = _unitOfWork.WorkOrders.GetWorkOrderFullInformationById(id);

        if (workOrder is null) throw new KeyNotFoundException("Work order not found");

        return workOrder.ToWorkOrderDTO();

    }
   public IEnumerable<GetWorkOrderDTO> GetMyWorkOrders(int clientId)
    {
        var workOrders = _unitOfWork.WorkOrders.GetWorkOrderByClientId(clientId);
            
        return workOrders.ToWorkOrderList();
    }


    public GetWorkOrderDTO CreateWorkOrder(CreateWorkOrderDTO createWorkOrderDTO)
    {
        var workOrder = createWorkOrderDTO.ToWorkOrder();

        var car = _unitOfWork.Cars.GetById(c => c.LicencePlate == createWorkOrderDTO.LicencePlate);
        if (car is null) throw new KeyNotFoundException($"Car with license plate {createWorkOrderDTO.LicencePlate} is not found");

        var client = _unitOfWork.Clients.GetById(cl => cl.Id == createWorkOrderDTO.ClientId);
        if (client is null) throw new KeyNotFoundException($"Client with id {createWorkOrderDTO.ClientId} is not found");

        if (car.ClientId != client.Id) throw new ArgumentException("The car does not belong to this client");

        workOrder.CarId = car.Id;
        workOrder.ClientId = client.Id;

        _unitOfWork.WorkOrders.Create(workOrder);
        _unitOfWork.Commit();

        return workOrder.ToWorkOrderDTO();

    }
    public GetWorkOrderDTO UpdateWorkOrder(int id, UpdateWorkOrderDTO updateWorkOrderDTO)
    {
        var getWorkOrder = _unitOfWork.WorkOrders.GetById(wo => wo.Id == id);
        if(getWorkOrder is null) throw new KeyNotFoundException($"Work order by id: {id} is not found");

        var client = _unitOfWork.Clients.GetById(c => c.Id == updateWorkOrderDTO.ClientId);
        if(client is null) throw new KeyNotFoundException($"Client by id: {updateWorkOrderDTO.ClientId} is not found");

        var car = _unitOfWork.Cars.GetById(c => c.Id == updateWorkOrderDTO.CarId);
        if (car is null) throw new KeyNotFoundException($"Car by id: {updateWorkOrderDTO.CarId} is not found");

        if (car.ClientId != client.Id) throw new ArgumentException("The car does not belong to this client");

        updateWorkOrderDTO.ToWorkOrder(getWorkOrder);

        _unitOfWork.WorkOrders.Update(getWorkOrder);
        _unitOfWork.Commit();

        return _unitOfWork.WorkOrders.GetWorkOrderFullInformationById(id)!.ToWorkOrderDTO();
    }

    public WorkOrder Delete(int id)
    {
        var workOrder = _unitOfWork.WorkOrders.GetById(wo => wo.Id == id);

        if (workOrder is null) throw new KeyNotFoundException($"Work order by id: {id} is not found");

        var delete = _unitOfWork.WorkOrders.Delete(workOrder);
        _unitOfWork.Commit();

        return workOrder;

    }

    public GetWorkOrderPartsDTO AddParts(CreateWorkOrderPartsDTO createWorkOrderPartsDTO)
    {
        var addPart = createWorkOrderPartsDTO.ToWorkOrderParts();

        var workOrder = _unitOfWork.WorkOrders.GetById(wo => wo.Id == createWorkOrderPartsDTO.WorkOrderId);
        if (workOrder is null) throw new KeyNotFoundException($"work order is not found");

        addPart.WorkOrderId = workOrder.Id;
        _unitOfWork.WorkOrderParts.Create(addPart);

        _unitOfWork.Commit();
        var dto = addPart.ToGetWorkOrderParts();

        return dto;
    }
}
