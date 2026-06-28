using NasimHesab.Domain.Entities.Commercial;

namespace NasimHesab.Domain.Interfaces;

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<Invoice?> GetWithItemsAsync(Guid id);
    Task<IReadOnlyList<Invoice>> GetByTypeAsync(InvoiceType type);
}
