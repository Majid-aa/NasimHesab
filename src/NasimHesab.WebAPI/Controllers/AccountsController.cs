using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NasimHesab.Application.Features.Accounts.Commands.CreateAccount;
using NasimHesab.Application.Features.Accounts.Commands.UpdateAccount;
using NasimHesab.Application.Features.Accounts.Commands.DeleteAccount;
using NasimHesab.Application.Features.Accounts.Queries.GetAccountsList;

namespace NasimHesab.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/accounts")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AccountsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var accounts = await _mediator.Send(new GetAccountsListQuery());
        return Ok(accounts);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command)
    {
        var accountId = await _mediator.Send(command);
        return Ok(new { id = accountId });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAccountCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        return Ok(new { success = result });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteAccountCommand { Id = id });
        return Ok(new { success = result });
    }
}
