using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace NasimHesab.Infrastructure.Identity;

/// <summary>
/// در زمان راه‌اندازی اپلیکیشن، نقش‌های سراسری از پیش تعریف‌شده را در دیتابیس seed می‌کند.
/// این متد idempotent است: اجرای چندباره مشکلی ایجاد نمی‌کند.
/// </summary>
public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");

        foreach (var roleName in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                if (result.Succeeded)
                {
                    logger.LogInformation("نقش {RoleName} ساخته شد.", roleName);
                }
                else
                {
                    logger.LogError("ساخت نقش {RoleName} ناموفق بود: {Errors}",
                        roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}