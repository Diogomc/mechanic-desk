using MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderPartsDTO;
using MechanicDesk.Models.WorkOrderAgg;

namespace MechanicDesk.Mappers.WorkOrderPartsMappers;

public static class GetWorkOrderPartsDTOMappingExtensions
{
    public static WorkOrderParts ToGetWorkOrderParts(this GetWorkOrderPartsDTO getWorkOrderPartsDTO)
    {
        return new WorkOrderParts
        {
            Id = getWorkOrderPartsDTO.Id,
            PartName = getWorkOrderPartsDTO.PartName,
            Price = getWorkOrderPartsDTO.Price
        };
    }
    public static GetWorkOrderPartsDTO ToGetWorkOrderParts(this WorkOrderParts workOrderParts)
    {
        return new GetWorkOrderPartsDTO
        {
            Id = workOrderParts.Id,
            PartName = workOrderParts.PartName,
            Price = workOrderParts.Price
        };
    }
}
