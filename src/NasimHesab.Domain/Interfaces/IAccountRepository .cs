using NasimHesab.Domain.Entities.Financial;

namespace NasimHesab.Domain.Interfaces;

public interface IAccountRepository : IRepository<Account>
{
    Task<IReadOnlyList<Account>> GetAccountTreeAsync();
    Task<Account?> GetByCodeAsync(string code);
}