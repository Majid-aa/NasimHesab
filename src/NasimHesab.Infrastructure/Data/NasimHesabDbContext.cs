using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Entities.Commercial;
using NasimHesab.Domain.Entities.Identity;
using NasimHesab.Infrastructure.Identity;

namespace NasimHesab.Infrastructure.Data;

public class NasimHesabDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public NasimHesabDbContext(DbContextOptions<NasimHesabDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<JournalEntryLine> JournalEntryLines => Set<JournalEntryLine>();
    public DbSet<FiscalYear> FiscalYears => Set<FiscalYear>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NasimHesabDbContext).Assembly);
    }
}


