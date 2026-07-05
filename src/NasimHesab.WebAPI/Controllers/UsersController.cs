using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NasimHesab.Application.Features.Auth.Commands.AddUserToTenant;
using NasimHesab.Application.Features.Auth.Commands.ChangeUserRole;
using NasimHesab.Application.Features.Auth.Queries.GetUsersInTenant;

namespace NasimHesab.WebAPI.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = "TenantAdminOnly")]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _mediator.Send(new GetUsersInTenantQuery());
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "TenantAdminOnly")]
    public async Task<IActionResult> AddUser([FromBody] AddUserToTenantCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{userId}/role")]
    [Authorize(Policy = "TenantAdminOnly")]
    public async Task<IActionResult> ChangeRole(Guid userId, [FromBody] ChangeRoleRequest request)
    {
        try
        {
            await _mediator.Send(new ChangeUserRoleCommand { UserId = userId, NewRole = request.NewRole });
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public record ChangeRoleRequest(string NewRole);