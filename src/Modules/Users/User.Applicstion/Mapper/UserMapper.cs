

using Users.Application.DTOs;
using Users.Domain.Entities;

namespace Users.Application.Mapper;

public static class UserMapper
{

    public static UserDto ToDto(this UserManagement user)
    {

        ArgumentNullException.ThrowIfNull(user);

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsActive = user.IsActive,
            LastLoginAt = user.LastLoginAt,
            Roles = user.Roles.ToList()
        };


    }
    public static List<UserDto> ToDtos(this IEnumerable<UserManagement> userDtos)
    {
        return [.. userDtos.Select(e => e.ToDto())];

    }

}
