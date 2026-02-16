using Users.Domain.Entities;

using MediatR;
using Users.Application.Commands;
using Users.Application.Common.Interfaces;
using Users.Application.DTOs;
using Users.Domain.Common.Results;
using Users.Application.Mapper;
namespace Users.Application.Commands;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public RegisterUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<Result<UserDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        // Check if user already exists
        var exists = await _userRepository.ExistsAsync(
            request.Email,
            request.Username,
            cancellationToken);

        if (!exists.IsSuccess)
        {
            return Error.Conflict(
                code: "User.AlreadyExists",
                description: "A user with this email or username already exists"
            );
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var createResult = UserManagement.Create(
            email: request.Email,
            username: request.Username,
            passwordHash: passwordHash,
            firstName: request.FirstName,
            lastName: request.LastName
        );

        if (!createResult.IsSuccess)
            return createResult.Errors;

        var user = createResult.Value;

        await _userRepository.AddAsync(user, cancellationToken);

        return user.ToDto();
    }
}
