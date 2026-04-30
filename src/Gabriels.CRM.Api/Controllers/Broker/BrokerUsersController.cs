using Gabriels.CRM.Application.Commands.Broker;
using Gabriels.CRM.Application.Queries.Broker;
using Gabriels.CRM.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers.Broker;

[ApiController]
[Route("api/v{version:apiVersion}/broker/users")]
[Authorize(Roles = "Broker,Admin")]
[EnableRateLimiting("per-user")]
public sealed class BrokerUsersController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<BrokerUsersController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? search,
        [FromQuery] string? role,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetBrokerUsersQuery(currentUser.WebsiteId, search, role, isActive, page, pageSize), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idUser:int}")]
    public async Task<IActionResult> GetById(int idUser, CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerUserByIdQuery(idUser), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBrokerUserRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} creating user {Email}", User.Identity?.Name, request.Email);
        var result = await mediator.Send(new CreateBrokerUserCommand(
            currentUser.WebsiteId,
            request.FirstName,
            request.LastName,
            request.Email,
            request.Role,
            request.SendWelcomeEmail), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("{idUser:int}")]
    public async Task<IActionResult> Update(int idUser, [FromBody] UpdateBrokerUserRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} updating user {IdUser}", User.Identity?.Name, idUser);
        await mediator.Send(new UpdateBrokerUserCommand(
            idUser,
            request.FirstName,
            request.LastName,
            request.Email,
            request.IdWebsite), ct);
        return NoContent();
    }

    [HttpPut("{idUser:int}/role")]
    public async Task<IActionResult> ChangeRole(int idUser, [FromBody] ChangeRoleRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} changing role of {IdUser} to {Role}",
            User.Identity?.Name, idUser, request.Role);
        await mediator.Send(new ChangeBrokerUserRoleCommand(idUser, request.Role), ct);
        return NoContent();
    }

    [HttpPut("{idUser:int}/suspend")]
    public async Task<IActionResult> Suspend(int idUser, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} suspending user {IdUser}", User.Identity?.Name, idUser);
        await mediator.Send(new SuspendBrokerUserCommand(idUser), ct);
        return NoContent();
    }

    [HttpPut("{idUser:int}/reactivate")]
    public async Task<IActionResult> Reactivate(int idUser, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} reactivating user {IdUser}", User.Identity?.Name, idUser);
        await mediator.Send(new ReactivateBrokerUserCommand(idUser), ct);
        return NoContent();
    }

    [HttpDelete("{idUser:int}")]
    public async Task<IActionResult> Delete(int idUser, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} deleting user {IdUser}", User.Identity?.Name, idUser);
        await mediator.Send(new DeleteBrokerUserCommand(idUser), ct);
        return NoContent();
    }

    [HttpPost("{idUser:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int idUser, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} triggering password reset for {IdUser}", User.Identity?.Name, idUser);
        await mediator.Send(new AdminResetBrokerUserPasswordCommand(idUser), ct);
        return NoContent();
    }

    [HttpGet("{idUser:int}/permissions")]
    public async Task<IActionResult> GetPermissions(int idUser, CancellationToken ct)
    {
        var result = await mediator.Send(new GetUserPermissionsQuery(idUser), ct);
        return Ok(result.Value);
    }

    [HttpPut("{idUser:int}/permissions")]
    public async Task<IActionResult> UpdatePermissions(int idUser, [FromBody] UpdatePermissionsRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateUserPermissionsCommand(idUser, request.Permissions), ct);
        return NoContent();
    }
}

public sealed record CreateBrokerUserRequest(
    string FirstName,
    string LastName,
    string Email,
    string Role,
    int? IdWebsite,
    bool SendWelcomeEmail = true);

public sealed record UpdateBrokerUserRequest(
    string? FirstName,
    string? LastName,
    string? Email,
    int? IdWebsite);

public sealed record ChangeRoleRequest(string Role);
public sealed record UpdatePermissionsRequest(Dictionary<string, bool> Permissions);

