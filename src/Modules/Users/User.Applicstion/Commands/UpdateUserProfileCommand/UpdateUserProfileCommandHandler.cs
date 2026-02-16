using MediatR;
using Users.Application.Common.Interfaces;
using Users.Application.DTOs;
using Users.Application.Mapper;
using SharedKernel.Common.Results;
using Users.Domain.Entities;

namespace Users.Application.Commands;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserProfileCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        // Get user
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

        // Update profile
        user.UpdateProfile(request.FirstName, request.LastName);

        // Save changes
        var updateResult = await _userRepository.UpdateAsync(user, cancellationToken);

        if (!updateResult.IsSuccess)
            return updateResult.Errors;

        // Return updated user
        return user.ToDto();
    }
}