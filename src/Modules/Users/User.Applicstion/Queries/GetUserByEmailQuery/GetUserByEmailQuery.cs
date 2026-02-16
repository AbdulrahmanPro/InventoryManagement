using MediatR;
using Users.Application.Common.Interfaces;
using Users.Application.DTOs;
using Users.Application.Mapper;
using SharedKernel.Common.Results;

namespace Users.Application.Queries;

public record GetUserByEmailQuery(string Email) : IRequest<Result<UserDto>>
{
}

public class GetUserByEmailQueryHandler : IRequestHandler<GetUserByEmailQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByEmailQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
    {
        var userResult = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (!userResult.IsSuccess)
            return userResult.Errors;

        var user = userResult.Value;

        if (user == null)
        {
            return Error.NotFound(
                code: "User.NotFound",
                description: $"User with email {request.Email} not found"
            );
        }

        return user.ToDto();
    }
}