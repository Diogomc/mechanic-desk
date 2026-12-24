namespace MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderPartsDTO;

public class GetWorkOrderPartsDTO
{
    public int Id { get; set; }
    public string PartName { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
