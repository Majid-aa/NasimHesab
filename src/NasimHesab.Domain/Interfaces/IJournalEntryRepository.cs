using NasimHesab.Domain.Entities.Financial;

namespace NasimHesab.Domain.Interfaces;

public interface IJournalEntryRepository : IRepository<JournalEntry>
{
    Task<IReadOnlyList<JournalEntry>> GetByFiscalYearAsync(Guid fiscalYearId);
    Task<JournalEntry?> GetWithLinesAsync(Guid id);
}
