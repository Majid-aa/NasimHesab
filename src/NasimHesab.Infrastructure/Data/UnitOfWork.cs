using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly NasimHesabDbContext _context;

    public UnitOfWork(NasimHesabDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}