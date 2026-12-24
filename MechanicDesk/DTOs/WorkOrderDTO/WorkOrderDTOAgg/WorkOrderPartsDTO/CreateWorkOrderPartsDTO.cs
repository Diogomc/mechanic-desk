using MechanicDesk.Models.WorkOrderAgg;

namespace MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderPartsDTO;

public class CreateWorkOrderPartsDTO
{
    public string PartName { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public int WorkOrderId { get; set; }
}
