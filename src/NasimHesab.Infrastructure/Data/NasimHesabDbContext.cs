using Microsoft.EntityFrameworkCore;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Entities.Commercial;

namespace NasimHesab.Infrastructure.Data;

public class NasimHesabDbContext : DbContext
{
    public NasimHesabDbContext(DbContextOptions<NasimHesabDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<JournalEntryLine> JournalEntryLines => Set<JournalEntryLine>();
    public DbSet<FiscalYear> FiscalYears => Set<FiscalYear>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NasimHesabDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

