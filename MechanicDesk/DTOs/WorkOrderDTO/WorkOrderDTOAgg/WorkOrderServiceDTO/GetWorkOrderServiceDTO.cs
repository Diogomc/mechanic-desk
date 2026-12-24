namespace MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderServiceDTO;

public class GetWorkOrderServiceDTO
{
    public int Id { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
