using MechanicDesk.DataBase;
using MechanicDesk.DTOs.LoginDTO;
using MechanicDesk.DTOs.RegisterDTO;
using MechanicDesk.DTOs.UserDTO;
using MechanicDesk.Mappers.UserMappers;
using MechanicDesk.Models;
using MechanicDesk.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MechanicDesk.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IRegisterService _registerService;
    private readonly ILoginService _loginService;
    private readonly AppDbContext _context;
    public AuthController(IRegisterService registerService, ILoginService loginService, AppDbContext context)
    {
        _registerService = registerService;
        _loginService = loginService;
        _context = context;
    }

    [HttpPost("Register")]
    [Authorize(Roles = Roles.Manager)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]

    public IActionResult Register(RegisterDTO registerDTO)
    {
    
            var user = _registerService.Register(registerDTO);
           return CreatedAtAction(nameof(Register), new { id = user.Id }, user.ToUserDTO());   
    }

    [HttpPost("Login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login(LoginDTO loginDTO)
    {
            var token = _loginService.Login(loginDTO);
            return Ok(new { token });  
    }

    [HttpGet]
    [Authorize(Roles = Roles.Manager)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<IEnumerable<GetUserDTO>> GetAllUser()
    {
        return Ok(_registerService.GetAllUsers().ToUserDTOList());
    }


    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Manager)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<GetUserDTO> Delete(int id)
    {
       
            var user = _context.Set<User>().FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound("User not found");
            _context.Set<User>().Remove(user);
            _context.SaveChanges();

            return Ok(user.ToUserDTO());             
    }
}
