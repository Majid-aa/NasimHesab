namespace NasimHesab.Domain.Entities.Identity;

/// <summary>
/// نماینده‌ی یک مستأجر (شرکت/کسب‌وکار) در سیستم چندمستأجری.
/// توجه: این Entity از BaseEntity ارث‌بری نمی‌کند چون خودش واحد ایزوله‌سازی (Tenant) است،
/// نه داده‌ای که باید بر اساس TenantId فیلتر شود.
/// </summary>
public class Tenant
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>نام نمایشی tenant (مثلاً نام مدیر یا نام تجاری کوتاه)</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>نام رسمی شرکت/کسب‌وکار</summary>
    public string CompanyName { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
