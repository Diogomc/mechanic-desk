namespace MechanicDesk.DTOs.UserDTO;

public class GetUserDTO
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
