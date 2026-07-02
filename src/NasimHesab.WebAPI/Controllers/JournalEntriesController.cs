using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NasimHesab.Application.Features.JournalEntries.Commands.CreateJournalEntry;
using NasimHesab.Application.Features.JournalEntries.Queries.GetJournalEntriesList;

namespace NasimHesab.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/journal-entries")]
public class JournalEntriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public JournalEntriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var entries = await _mediator.Send(new GetJournalEntriesListQuery());
        return Ok(entries);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJournalEntryCommand command)
    {
        var id = await _mediator.Send(command);
        return Ok(new { id });
    }
}
