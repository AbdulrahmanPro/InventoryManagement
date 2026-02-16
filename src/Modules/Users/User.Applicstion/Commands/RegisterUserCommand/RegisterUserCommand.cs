using FluentValidation;
using MediatR;
using Users.Application.DTOs;
using Users.Domain.Common.Results;
using Users.Domain.Entities;

namespace Users.Application.Commands;

public record RegisterUserCommand : IRequest<Result<UserDto>>
{
    public string Email { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
}
