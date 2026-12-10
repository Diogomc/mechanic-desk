using MechanicDesk.Models;

namespace MechanicDesk.DTOs.ClientDTO;

public class UpdateClientDTO
{
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
}
