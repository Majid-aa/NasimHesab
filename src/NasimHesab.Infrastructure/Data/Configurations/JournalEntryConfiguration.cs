using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NasimHesab.Domain.Entities.Financial;

namespace NasimHesab.Infrastructure.Data.Configurations;

public class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("JournalEntries");
        builder.HasKey(j => j.Id);

        builder.Property(j => j.DocumentNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(j => j.Description)
            .HasMaxLength(500);

        // جلوگیری از Map شدن propertyهای محاسباتی (Computed at runtime, not in DB)
        builder.Ignore(j => j.TotalDebit);
        builder.Ignore(j => j.TotalCredit);
        builder.Ignore(j => j.IsBalanced);

        builder.HasOne(j => j.FiscalYear)
            .WithMany(f => f.JournalEntries)
            .HasForeignKey(j => j.FiscalYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(j => j.DocumentDate);
        builder.HasQueryFilter(j => !j.IsDeleted);
    }
}