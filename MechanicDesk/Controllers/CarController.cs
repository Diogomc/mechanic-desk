using MechanicDesk.DTOs.CarDTO;
using MechanicDesk.Extensions;
using MechanicDesk.Models;
using MechanicDesk.Services;
using MechanicDesk.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MechanicDesk.Controllers;

[ApiController]
[Route("[controller]")]
public class CarController : ControllerBase
{
    private readonly ICarServices _carServices;

    public CarController(ICarServices carServices)
    {
        _carServices = carServices;
    }

    [HttpGet]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<IEnumerable<GetCarDTO>> GetAllCars()
    {
        return Ok(_carServices.GetAllCars());
    }

    [HttpGet("myCars")]
    [Authorize(Roles = Roles.Client)]
    public ActionResult<IEnumerable<GetCarDTO>> GetMyCars()
    {
        var clientId = User.GetClientId();
        if (clientId is null) return Forbid();

        return Ok(_carServices.GetMyCar(clientId.Value));
    }

    [HttpGet("{id:int}", Name = "GetCarById")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetCarDTO> GetCarById(int id)
    {
       return Ok(_carServices.GetCarByID(id)); 
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetCarDTO> CreateCar(CreateCarDTO createCarDTO)
    {
       var create = _carServices.CreateCar(createCarDTO);
       return CreatedAtAction(nameof(GetCarById), new { id = create.Id }, create); 
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<GetCarDTO> UpdateCar(int id, UpdateCarDTO updateCarDTO)
    {      
       var update = _carServices.UpdateCar(id, updateCarDTO);
       return Ok(update);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Manager}, {Roles.Mechanic}")]
    public ActionResult<Car> DeleteCar(int id)
    {
        var car = _carServices.Delete(id);
        return Ok(car);
    }
}
