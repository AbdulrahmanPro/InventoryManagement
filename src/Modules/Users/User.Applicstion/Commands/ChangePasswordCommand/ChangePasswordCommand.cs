using FluentValidation;
using MediatR;
using Users.Application.Common.Interfaces;
using SharedKernel.Common.Results;

namespace Users.Application.Commands;

public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : IRequest<Result<Updated>>
{
}
