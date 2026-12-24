using MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderPartsDTO;
using MechanicDesk.Models.WorkOrderAgg;

namespace MechanicDesk.Mappers.WorkOrderPartsMappers
{
    public static class CreateWorkOrderPartsDTOMappingExtensions
    {
        public static WorkOrderParts ToWorkOrderParts(this CreateWorkOrderPartsDTO createWorkOrderPartsDTO)
        {
            return new WorkOrderParts
            {
                PartName = createWorkOrderPartsDTO.PartName,
                Price = createWorkOrderPartsDTO.Price,
                WorkOrderId = createWorkOrderPartsDTO.WorkOrderId
            };
        }
        public static CreateWorkOrderPartsDTO ToCreateWorkOrderPartsDTO(this WorkOrderParts workOrderParts)
        {
            return new CreateWorkOrderPartsDTO
            {
                PartName = workOrderParts.PartName,
                Price = workOrderParts.Price,
                WorkOrderId = workOrderParts.WorkOrderId
            };
        }
    }
}
