using MechanicDesk.DTOs.CarDTO;
using MechanicDesk.DTOs.ClientDTO;
using MechanicDesk.Models;
using MechanicDesk.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MechanicDesk.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientController : ControllerBase
{
    private readonly IClientServices _clientServices;

    public ClientController(IClientServices clientServices)
    {
        _clientServices = clientServices;
    }

    [HttpGet]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<IEnumerable<GetClientDTO>> GetAllClients()
    {
        return Ok(_clientServices.GetAll());
    }
    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetClientDTO> GetById(int id)
    {
        try {
            var client = _clientServices.GetById(id);
            return Ok(client);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Client by id: {id} is not found");
        }
    }
    [HttpGet("myCars/{clientId:int}")]
    public ActionResult<IEnumerable<GetCarDTO>> GetMyCars(int clientId)
    {
        var client = _clientServices.GetById(clientId);
        return Ok(client.Cars);

    }
    [HttpPost]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetClientDTO> CreateClient(CreateClientDTO createClientDTO)
    { 
            var create = _clientServices.Create(createClientDTO);
            return CreatedAtAction(nameof(GetById), new { id = create.Id }, create);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetClientDTO> UpdateClient(int id, UpdateClientDTO updateClientDTO)
    {
            var update = _clientServices.Update(id, updateClientDTO);
            return Ok(update);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Manager)]
    public IActionResult DeleteClient(int id)
    {
            _clientServices.Delete(id);
            return NoContent();
    }      
                
}
