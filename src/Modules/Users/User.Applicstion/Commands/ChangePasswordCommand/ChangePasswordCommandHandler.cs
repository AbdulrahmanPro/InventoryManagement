using MediatR;
using Users.Application.Common.Interfaces;
using SharedKernel.Common.Results;

namespace Users.Application.Commands;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result<Updated>>
{
    private readonly IUserRepository _userRepository;

    public ChangePasswordCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<Updated>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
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

        // Verify current password (in real app, use password hasher)
        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return Error.Validation(
                code: "User.InvalidPassword",
                description: "Current password is incorrect"
            );
        }

        // Hash new password
        string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        // Change password
        user.ChangePassword(newPasswordHash);

        // Save changes
        return await _userRepository.UpdateAsync(user, cancellationToken);
    }
}