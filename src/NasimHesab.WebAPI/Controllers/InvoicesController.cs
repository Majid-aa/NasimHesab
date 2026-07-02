using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NasimHesab.Application.Features.Invoices.Commands.CreateInvoice;
using NasimHesab.Application.Features.Invoices.Queries.GetInvoicesList;

namespace NasimHesab.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/invoices")]
public class InvoicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public InvoicesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var invoices = await _mediator.Send(new GetInvoicesListQuery());
        return Ok(invoices);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(new { id });
    }
}
