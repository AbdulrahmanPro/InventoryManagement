using FluentValidation;
using MediatR;
using Users.Application.Common.Interfaces;
using Users.Domain.Common.Results;

namespace Users.Application.Commands;

public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : IRequest<Result<Updated>>
{
}
