using Microsoft.EntityFrameworkCore;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Interfaces;
using NasimHesab.Infrastructure.Data;

namespace NasimHesab.Infrastructure.Repositories;

public class AccountRepository : Repository<Account>, IAccountRepository
{
    public AccountRepository(NasimHesabDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Account>> GetAccountTreeAsync()
    {
        return await _context.Accounts
            .Include(a => a.ChildAccounts)
            .Where(a => a.ParentAccountId == null)
            .ToListAsync();
    }

    public async Task<Account?> GetByCodeAsync(string code)
    {
        return await _context.Accounts
            .FirstOrDefaultAsync(a => a.Code == code);
    }
}