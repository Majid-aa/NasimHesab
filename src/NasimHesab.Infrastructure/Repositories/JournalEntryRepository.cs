using Microsoft.EntityFrameworkCore;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Interfaces;
using NasimHesab.Infrastructure.Data;

namespace NasimHesab.Infrastructure.Repositories;

public class JournalEntryRepository : Repository<JournalEntry>, IJournalEntryRepository
{
    public JournalEntryRepository(NasimHesabDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<JournalEntry>> GetByFiscalYearAsync(Guid fiscalYearId)
    {
        return await _context.JournalEntries
            .Where(j => j.FiscalYearId == fiscalYearId)
            .Include(j => j.Lines)
            .OrderByDescending(j => j.DocumentDate)
            .ToListAsync();
    }

    public async Task<JournalEntry?> GetWithLinesAsync(Guid id)
    {
        return await _context.JournalEntries
            .Include(j => j.Lines)
                .ThenInclude(l => l.Account)
            .FirstOrDefaultAsync(j => j.Id == id);
    }
}
