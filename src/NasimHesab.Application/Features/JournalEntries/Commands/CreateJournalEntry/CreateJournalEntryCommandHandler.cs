using MediatR;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.JournalEntries.Commands.CreateJournalEntry;

public class CreateJournalEntryCommandHandler : IRequestHandler<CreateJournalEntryCommand, Guid>
{
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateJournalEntryCommandHandler(
        IJournalEntryRepository journalEntryRepository,
        IUnitOfWork unitOfWork)
    {
        _journalEntryRepository = journalEntryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateJournalEntryCommand request, CancellationToken cancellationToken)
    {
        var journalEntry = new JournalEntry
        {
            DocumentNumber = request.DocumentNumber,
            DocumentDate = request.DocumentDate,
            Type = request.Type,
            Description = request.Description,
            FiscalYearId = request.FiscalYearId,
            Status = JournalEntryStatus.Draft
        };

        foreach (var line in request.Lines)
        {
            journalEntry.Lines.Add(new JournalEntryLine
            {
                AccountId = line.AccountId,
                Debit = line.Debit,
                Credit = line.Credit,
                Description = line.Description
            });
        }

        await _journalEntryRepository.AddAsync(journalEntry);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return journalEntry.Id;
    }
}
