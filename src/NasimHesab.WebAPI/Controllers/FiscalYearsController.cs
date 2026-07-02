using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NasimHesab.Application.Features.FiscalYears.Commands.CreateFiscalYear;
using NasimHesab.Application.Features.FiscalYears.Queries.GetFiscalYearsList;

namespace NasimHesab.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/fiscal-years")]
public class FiscalYearsController : ControllerBase
{
    private readonly IMediator _mediator;

    public FiscalYearsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var years = await _mediator.Send(new GetFiscalYearsListQuery());
        return Ok(years);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFiscalYearCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(new { id });
    }
}
