using NasimHesab.Domain.Common;

namespace NasimHesab.Domain.Entities.Financial;

public enum JournalEntryType
{
    Manual = 1,      // دستی
    Automatic = 2    // اتوماتیک (از فاکتور و غیره)
}

public enum JournalEntryStatus
{
    Draft = 1,       // پیش‌نویس
    Approved = 2,    // تایید شده
    Cancelled = 3    // لغو شده
}

public class JournalEntry : BaseEntity
{
    public string DocumentNumber { get; set; } = string.Empty;  // شماره سند
    public DateTime DocumentDate { get; set; }                  // تاریخ سند
    public JournalEntryType Type { get; set; }
    public JournalEntryStatus Status { get; set; } = JournalEntryStatus.Draft;
    public string Description { get; set; } = string.Empty;     // شرح سند

    public Guid FiscalYearId { get; set; }
    public FiscalYear FiscalYear { get; set; } = null!;

    public ICollection<JournalEntryLine> Lines { get; set; } = new List<JournalEntryLine>();

    // محاسبه جمع بدهکار و بستانکار (برای کنترل تراز بودن سند)
    public decimal TotalDebit => Lines.Sum(l => l.Debit);
    public decimal TotalCredit => Lines.Sum(l => l.Credit);
    public bool IsBalanced => TotalDebit == TotalCredit;
}