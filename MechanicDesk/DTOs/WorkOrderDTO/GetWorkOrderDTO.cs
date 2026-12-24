using MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderPartsDTO;
using MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderServiceDTO;
using MechanicDesk.Models.WorkOrderAgg;

namespace MechanicDesk.DTOs.WorkOrderDTO;

public class GetWorkOrderDTO
{
    public int Id { get; set; }
    public string ProblemDescription { get; set; } = string.Empty;
    public DateTime InitialDate { get; set; }
    public DateTime? FinalDate { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public bool IsFinished { get; set; }
    public int ClientId { get; set; }
    public int CarId { get; set; }

    public List<GetWorkOrderServiceDTO> WorkOrderServices { get; set; } = new();
    public List<GetWorkOrderPartsDTO> WorkOrderParts { get; set; } = new();
}
