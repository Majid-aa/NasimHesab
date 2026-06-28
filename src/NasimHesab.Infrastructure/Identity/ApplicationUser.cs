using Microsoft.AspNetCore.Identity;
using NasimHesab.Domain.Entities.Identity;

namespace NasimHesab.Infrastructure.Identity;

/// <summary>
/// کاربر سیستم بر پایه‌ی ASP.NET Core Identity.
/// عمداً در لایه‌ی Infrastructure قرار دارد (نه Domain) چون IdentityUser یک
/// وابستگی فریم‌ورکی است و طبق اصول Clean Architecture، Domain نباید به آن وابسته باشد.
/// هر کاربر دقیقاً به یک Tenant (که در Domain تعریف شده) تعلق دارد.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    /// <summary>نام کامل کاربر برای نمایش در UI (Identity فقط UserName/Email دارد)</summary>
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
