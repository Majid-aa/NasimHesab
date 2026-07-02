using NasimHesab.Domain.Entities.Identity;

namespace NasimHesab.Domain.Interfaces;

public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(Guid id);
    Task<Tenant> AddAsync(Tenant tenant);
    void Update(Tenant tenant);
}