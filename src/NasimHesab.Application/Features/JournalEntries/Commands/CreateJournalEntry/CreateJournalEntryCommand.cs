using MediatR;
using NasimHesab.Domain.Entities.Financial;

namespace NasimHesab.Application.Features.JournalEntries.Commands.CreateJournalEntry;

public class JournalEntryLineRequest
{
    public Guid AccountId { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }
}

public class CreateJournalEntryCommand : IRequest<Guid>
{
    public string DocumentNumber { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; }
    public JournalEntryType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public Guid FiscalYearId { get; set; }
    public List<JournalEntryLineRequest> Lines { get; set; } = new();
}
