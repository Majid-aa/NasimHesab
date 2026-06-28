using NasimHesab.Domain.Entities.Financial;

namespace NasimHesab.Domain.Interfaces;

public interface IFiscalYearRepository : IRepository<FiscalYear>
{
    Task<FiscalYear?> GetCurrentFiscalYearAsync();
}
