using Microsoft.EntityFrameworkCore;
using NasimHesab.Domain.Entities.Commercial;
using NasimHesab.Domain.Interfaces;
using NasimHesab.Infrastructure.Data;

namespace NasimHesab.Infrastructure.Repositories;

public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(NasimHesabDbContext context) : base(context)
    {
    }

    public async Task<Invoice?> GetWithItemsAsync(Guid id)
    {
        return await _context.Invoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<IReadOnlyList<Invoice>> GetByTypeAsync(InvoiceType type)
    {
        return await _context.Invoices
            .Where(i => i.Type == type)
            .Include(i => i.Items)
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync();
    }
}
