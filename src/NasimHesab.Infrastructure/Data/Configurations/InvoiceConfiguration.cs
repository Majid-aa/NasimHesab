using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NasimHesab.Domain.Entities.Commercial;

namespace NasimHesab.Infrastructure.Data.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.CustomerName).HasMaxLength(200);
        builder.Property(i => i.CustomerPhone).HasMaxLength(20);
        builder.Property(i => i.Description).HasMaxLength(500);

        builder.Property(i => i.TotalAmount).HasColumnType("decimal(18,2)");
        builder.Property(i => i.TaxAmount).HasColumnType("decimal(18,2)");
        builder.Property(i => i.NetAmount).HasColumnType("decimal(18,2)");

        builder.HasIndex(i => new { i.TenantId, i.InvoiceNumber }).IsUnique();
        builder.HasIndex(i => i.InvoiceDate);

        builder.HasQueryFilter(i => !i.IsDeleted);
    }
}
