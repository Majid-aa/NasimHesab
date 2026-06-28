using NasimHesab.Domain.Common;

namespace NasimHesab.Domain.Entities.Financial;

public class JournalEntryLine : BaseEntity
{
    public Guid JournalEntryId { get; set; }
    public JournalEntry JournalEntry { get; set; } = null!;

    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;

    public decimal Debit { get; set; } = 0;     // بدهکار
    public decimal Credit { get; set; } = 0;    // بستانکار
    public string? Description { get; set; }    // شرح سطر

    public Guid? CostCenterId { get; set; }      // مرکز هزینه (اختیاری)
}