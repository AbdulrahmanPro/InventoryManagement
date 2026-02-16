using FluentValidation;
using MediatR;
using Users.Application.DTOs;
using Users.Domain.Common.Results;

namespace Users.Application.Commands;

public record UpdateUserProfileCommand(Guid UserId, string? FirstName, string? LastName) : IRequest<Result<UserDto>>
{
}
