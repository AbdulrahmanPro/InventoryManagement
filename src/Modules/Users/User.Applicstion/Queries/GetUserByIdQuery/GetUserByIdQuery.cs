
using MediatR;
using Users.Application.Common.Interfaces;
using Users.Application.DTOs;
using Users.Application.Mapper;
using Users.Domain.Common.Results;

namespace Users.Application.Queries;

public record GetUserByIdQuery(Guid UserId) : IRequest<Result<UserDto>>
{
}

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var userResult = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

        if (!userResult.IsSuccess)
            return userResult.Errors;

        var user = userResult.Value;

        if (user == null)
        {
            return Error.NotFound(
                code: "User.NotFound",
                description: $"User with ID {request.UserId} not found"
            );
        }

        return user.ToDto();
    }
}