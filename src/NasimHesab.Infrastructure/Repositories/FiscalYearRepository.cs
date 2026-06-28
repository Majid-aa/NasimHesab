using Microsoft.EntityFrameworkCore;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Interfaces;
using NasimHesab.Infrastructure.Data;

namespace NasimHesab.Infrastructure.Repositories;

public class FiscalYearRepository : Repository<FiscalYear>, IFiscalYearRepository
{
    public FiscalYearRepository(NasimHesabDbContext context) : base(context)
    {
    }

    public async Task<FiscalYear?> GetCurrentFiscalYearAsync()
    {
        return await _context.FiscalYears
            .Where(f => f.IsCurrent && !f.IsClosed)
            .FirstOrDefaultAsync();
    }
}
