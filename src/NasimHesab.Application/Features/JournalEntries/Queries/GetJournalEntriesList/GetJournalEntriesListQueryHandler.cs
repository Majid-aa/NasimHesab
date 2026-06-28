using MediatR;
using NasimHesab.Application.DTOs;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.JournalEntries.Queries.GetJournalEntriesList;

public class GetJournalEntriesListQueryHandler : IRequestHandler<GetJournalEntriesListQuery, IReadOnlyList<JournalEntryDto>>
{
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly IAccountRepository _accountRepository;

    public GetJournalEntriesListQueryHandler(
        IJournalEntryRepository journalEntryRepository,
        IAccountRepository accountRepository)
    {
        _journalEntryRepository = journalEntryRepository;
        _accountRepository = accountRepository;
    }

    public async Task<IReadOnlyList<JournalEntryDto>> Handle(GetJournalEntriesListQuery request, CancellationToken cancellationToken)
    {
        var entries = await _journalEntryRepository.GetAllAsync();
        var accounts = await _accountRepository.GetAllAsync();
        var accountsDict = accounts.ToDictionary(a => a.Id, a => a);

        var result = new List<JournalEntryDto>();

        foreach (var entry in entries)
        {
            var dto = new JournalEntryDto
            {
                Id = entry.Id,
                DocumentNumber = entry.DocumentNumber,
                DocumentDate = entry.DocumentDate,
                Type = entry.Type,
                Status = entry.Status,
                Description = entry.Description,
                FiscalYearId = entry.FiscalYearId,
                TotalDebit = entry.Lines.Sum(l => l.Debit),
                TotalCredit = entry.Lines.Sum(l => l.Credit),
                Lines = entry.Lines.Select(l => new JournalEntryLineDto
                {
                    Id = l.Id,
                    AccountId = l.AccountId,
                    AccountCode = accountsDict.TryGetValue(l.AccountId, out var acc) ? acc.Code : "",
                    AccountName = accountsDict.TryGetValue(l.AccountId, out var acc2) ? acc2.Name : "",
                    Debit = l.Debit,
                    Credit = l.Credit,
                    Description = l.Description
                }).ToList()
            };

            result.Add(dto);
        }

        return result.OrderByDescending(e => e.DocumentDate).ToList();
    }
}
