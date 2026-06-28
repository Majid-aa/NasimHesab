using NasimHesab.Domain.Common;
using NasimHesab.Domain.Enums;

namespace NasimHesab.Domain.Entities.Financial;

public class Account : BaseEntity
{
    public string Code { get; set; } = string.Empty;       // کد حساب مثل 1-10-100
    public string Name { get; set; } = string.Empty;        // عنوان حساب
    public AccountType Type { get; set; }                   // نوع حساب
    public AccountNature Nature { get; set; }                // ماهیت (بدهکار/بستانکار)
    public bool IsDetailAccount { get; set; }                // آیا حساب تفصیلی است؟
    public bool IsActive { get; set; } = true;

    // ساختار درختی (Self-Referencing)
    public Guid? ParentAccountId { get; set; }
    public Account? ParentAccount { get; set; }
    public ICollection<Account> ChildAccounts { get; set; } = new List<Account>();

    // ارتباط با سطرهای سند
    public ICollection<JournalEntryLine> JournalEntryLines { get; set; } = new List<JournalEntryLine>();
}