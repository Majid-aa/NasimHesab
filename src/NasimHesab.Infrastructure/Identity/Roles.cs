namespace NasimHesab.Infrastructure.Identity;

/// <summary>
/// نام‌های ثابت نقش‌های سراسری سیستم.
/// این نقش‌ها از پیش در دیتابیس seed می‌شوند (نه per-tenant)؛
/// هر Tenant فقط از بین این نقش‌های آماده به کاربرهای خودش تخصیص می‌دهد.
/// </summary>
public static class Roles
{
    /// <summary>مدیر کامل Tenant: دسترسی کامل + مدیریت کاربران همان Tenant</summary>
    public const string TenantAdmin = "TenantAdmin";

    /// <summary>دسترسی کامل به همه‌ی ماژول‌های حسابداری، بدون مدیریت کاربر</summary>
    public const string Accountant = "Accountant";

    /// <summary>فقط مشاهده</summary>
    public const string Viewer = "Viewer";

    public static readonly string[] All = [TenantAdmin, Accountant, Viewer];
}
