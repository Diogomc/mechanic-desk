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
    [HttpPost]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetClientDTO> CreateClient(CreateClientDTO createClientDTO)
    {
        try {
            var create = _clientServices.Create(createClientDTO);

            return CreatedAtAction(nameof(GetById), new { id = create.Id }, create);

        } catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<UpdateClientDTO> UpdateClient(int id, UpdateClientDTO updateClientDTO)
    {
        try
        {
            var update = _clientServices.Update(id, updateClientDTO);
            return Ok(update);
        }
        catch (ArgumentException ae)
        {
            return BadRequest(ae.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }      
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles.Manager)]
    public IActionResult DeleteClient(int id)
    {
        try { 
            _clientServices.Delete(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }      
                
}
