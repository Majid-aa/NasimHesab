using Microsoft.EntityFrameworkCore;
using NasimHesab.Domain.Entities.Identity;
using NasimHesab.Domain.Interfaces;
using NasimHesab.Infrastructure.Data;

namespace NasimHesab.Infrastructure.Repositories;

public class TenantRepository : ITenantRepository
{
    private readonly NasimHesabDbContext _context;

    public TenantRepository(NasimHesabDbContext context)
    {
        _context = context;
    }

    public async Task<Tenant?> GetByIdAsync(Guid id)
        => await _context.Tenants.FirstOrDefaultAsync(t => t.Id == id);

    public async Task<Tenant> AddAsync(Tenant tenant)
    {
        await _context.Tenants.AddAsync(tenant);
        return tenant;
    }

    public void Update(Tenant tenant)
        => _context.Tenants.Update(tenant);
}