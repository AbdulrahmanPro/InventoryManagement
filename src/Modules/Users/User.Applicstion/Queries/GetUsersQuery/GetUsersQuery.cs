using MediatR;
using Users.Application.Common.Interfaces;
using Users.Application.DTOs;
using Users.Application.Mapper;
using Users.Domain.Common.Results;

namespace Users.Application.Queries;

public record GetUsersQuery : IRequest<Result<IEnumerable<UserDto>>>
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<IEnumerable<UserDto>>>
{
    private readonly IUserRepository _userRepository;

    public GetUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<IEnumerable<UserDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var usersResult = await _userRepository.GetAllAsync(request.Page, request.PageSize, cancellationToken);

        if (!usersResult.IsSuccess)
            return usersResult.Errors;

        return usersResult.Value.ToDtos();
    }
}