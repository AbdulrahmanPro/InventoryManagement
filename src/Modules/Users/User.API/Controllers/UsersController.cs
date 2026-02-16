using AlatrafClinic.Api.Controllers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Users.API.Request;
using Users.Application.Commands;
using Users.Application.DTOs;
using Users.Application.Queries;
using Users.Domain.Common.Results;


namespace Users.API.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/users")]
[ApiVersion("1.0")]
public sealed class UsersController(ISender sender) : ApiController
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Registers a new user")]
    [EndpointDescription("Creates a user account with the provided details.")]
    [EndpointName("RegisterUser")]
    public async Task<IActionResult> Register(
     [FromBody] RegisterUserRequest request,
     CancellationToken ct = default)
    {
        var command = new RegisterUserCommand
        {
            Email = request.Email,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName
        };
        var result = await sender.Send(command, ct);
        return result.Match(
            user => CreatedAtRoute(
                routeName: "GetUserById",
                routeValues: new { version = "1.0", id = user.Id },
                value: user
            ),
            Problem
        );
    }
    [HttpGet("{id:guid}", Name = "GetUserById")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves a user by ID")]
    [EndpointName("GetUserById")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
    {
        var query = new GetUserByIdQuery(id);
        var result = await sender.Send(query, ct);
        return result.Match(Ok, Problem);
    }

    [HttpGet("by-email/{email}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves a user by email address")]
    public async Task<IActionResult> GetByEmail(string email, CancellationToken ct = default)
    {
        var query = new GetUserByEmailQuery(email);
        var result = await sender.Send(query, ct);
        return result.Match(Ok, Problem);
    }



    [HttpPut("{id:guid}/profile")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Updates a user's profile")]
    public async Task<IActionResult> UpdateProfile(
        Guid id,
        [FromBody] UpdateUserProfileRequest request,
        CancellationToken ct = default)
    {
        var command = new UpdateUserProfileCommand(
            id,
            request.FirstName,
            request.LastName
        );
        var result = await sender.Send(command, ct);
        return result.Match(Ok, Problem);
    }

    [HttpPost("{id:guid}/change-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Changes the user's password")]
    public async Task<IActionResult> ChangePassword(
        Guid id,
        [FromBody] ChangePasswordRequest request,
        CancellationToken ct = default)
    {
        var command = new ChangePasswordCommand(
            id,
            request.CurrentPassword,
            request.NewPassword
        );
        var result = await sender.Send(command, ct);
        return result.Match(_ => NoContent(), Problem);
    }
}