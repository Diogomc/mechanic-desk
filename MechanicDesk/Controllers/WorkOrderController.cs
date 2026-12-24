using MechanicDesk.DTOs.WorkOrderDTO;
using MechanicDesk.DTOs.WorkOrderDTO.WorkOrderDTOAgg.WorkOrderPartsDTO;
using MechanicDesk.Extensions;
using MechanicDesk.Models;
using MechanicDesk.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MechanicDesk.Controllers;

[ApiController]
[Route("[controller]")]
public class WorkOrderController : ControllerBase
{
    private readonly IWorkOrderService _workOrderService;
    public WorkOrderController(IWorkOrderService workOrderService)
    {
        _workOrderService = workOrderService;
    }
    [HttpGet]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<IEnumerable<GetWorkOrderDTO>> GetAllWorkOrders()
    {
        return Ok(_workOrderService.GetAllWorkOrders());
    }

    [HttpGet("{id:int}", Name = "GetWorkOrderById")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetWorkOrderDTO> GetById(int id)
    {
            var workOrder = _workOrderService.GetById(id);
            return Ok(workOrder);
    }
    [HttpGet("MyWorkOrders")]
    [Authorize(Roles = Roles.Client)]
    public ActionResult<IEnumerable<GetWorkOrderDTO>> GetWorkOrdersByClientId()
    {
        var clientId = User.GetClientId();
        if (clientId is null) return Forbid();

        return Ok(_workOrderService.GetMyWorkOrders(clientId.Value));
    }

    [HttpPost("Parts")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetWorkOrderPartsDTO> AddParts(CreateWorkOrderPartsDTO createWorkOrderPartsDTO)
    {
        var create = _workOrderService.AddParts(createWorkOrderPartsDTO);
        return CreatedAtAction(nameof(GetById), new { id = create.Id }, create);
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetWorkOrderDTO> CreateWorkOrder(CreateWorkOrderDTO createWorkOrderDTO)
    {
            var create = _workOrderService.CreateWorkOrder(createWorkOrderDTO);
            return CreatedAtAction(nameof(GetById), new { id = create.Id}, create);    
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetWorkOrderDTO> UpdateWorkOrder(int id, UpdateWorkOrderDTO updateWorkOrderDTO)
    {
            var update = _workOrderService.UpdateWorkOrder(id, updateWorkOrderDTO);
            return Ok(update);
    }
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult DeleteWorkOrder(int id)
    {
            var deleted = _workOrderService.Delete(id);
            return Ok(deleted);   
    }
}
