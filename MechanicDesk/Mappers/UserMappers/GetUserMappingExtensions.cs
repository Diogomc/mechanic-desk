using MechanicDesk.DTOs.UserDTO;
using MechanicDesk.Models;

namespace MechanicDesk.Mappers.UserMappers;

public static class GetUserMappingExtensions
{
    public static GetUserDTO ToUserDTO(this User user)
    {
        return new GetUserDTO
        {
            Id = user.Id,
            UserName = user.UserName,
            Role = user.Role,
        };
    }
    public static IEnumerable<GetUserDTO> ToUserDTOList(this IEnumerable<User> users)
    {
        return users.Select(user => new GetUserDTO
        {
            Id = user.Id,
            UserName = user.UserName,
            Role = user.Role,
        });
    }
}
