using NasimHesab.Domain.Common;

namespace NasimHesab.Domain.Entities.Financial;

public class FiscalYear : BaseEntity
{
    public string Title { get; set; } = string.Empty;   // مثلاً "سال مالی 1404"
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsClosed { get; set; } = false;          // آیا سال مالی بسته شده؟
    public bool IsCurrent { get; set; } = false;         // آیا سال مالی جاری است؟

    public ICollection<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();
}