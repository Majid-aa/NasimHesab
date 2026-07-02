# فاز ۳: ICurrentUserService + Global Query Filter + [Authorize]
# اجرا از ریشه‌ی پروژه: D:\Projects\NasimHesab

$root = $PSScriptRoot

function Write-File($path, $content) {
    $fullPath = Join-Path $root $path
    $dir = Split-Path $fullPath -Parent
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [System.IO.File]::WriteAllText($fullPath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: $path" -ForegroundColor Green
}

# 1. ICurrentUserService
Write-File "src\NasimHesab.Application\Common\Interfaces\ICurrentUserService.cs" @'
namespace NasimHesab.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    Guid TenantId { get; }
    string Role { get; }
    bool IsAuthenticated { get; }
}
'@

# 2. CurrentUserService (WebAPI)
Write-File "src\NasimHesab.WebAPI\Services\CurrentUserService.cs" @'
using System.Security.Claims;
using NasimHesab.Application.Common.Interfaces;

namespace NasimHesab.WebAPI.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public Guid UserId
    {
        get
        {
            var value = User?.FindFirstValue("UserId");
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }

    public Guid TenantId
    {
        get
        {
            var value = User?.FindFirstValue("TenantId");
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }

    public string Role => User?.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
}
'@

# 3. DbContext با Global Query Filter
Write-File "src\NasimHesab.Infrastructure\Data\NasimHesabDbContext.cs" @'
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NasimHesab.Application.Common.Interfaces;
using NasimHesab.Domain.Common;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Entities.Commercial;
using NasimHesab.Domain.Entities.Identity;
using NasimHesab.Infrastructure.Identity;

namespace NasimHesab.Infrastructure.Data;

public class NasimHesabDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly ICurrentUserService? _currentUserService;

    public NasimHesabDbContext(
        DbContextOptions<NasimHesabDbContext> options,
        ICurrentUserService? currentUserService = null)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<JournalEntryLine> JournalEntryLines => Set<JournalEntryLine>();
    public DbSet<FiscalYear> FiscalYears => Set<FiscalYear>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NasimHesabDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(NasimHesabDbContext)
                    .GetMethod(nameof(SetTenantFilter),
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(this, [modelBuilder]);
            }
        }
    }

    private void SetTenantFilter<T>(ModelBuilder modelBuilder) where T : BaseEntity
    {
        modelBuilder.Entity<T>().HasQueryFilter(e =>
            _currentUserService == null ||
            !_currentUserService.IsAuthenticated ||
            e.TenantId == _currentUserService.TenantId);
    }
}
'@

# 4. Program.cs - add using NasimHesab.WebAPI.Services + register HttpContextAccessor + CurrentUserService
$programPath = Join-Path $root "src\NasimHesab.WebAPI\Program.cs"
$program = [System.IO.File]::ReadAllText($programPath)

if ($program -notmatch "CurrentUserService") {
    $program = $program -replace '(using NasimHesab\.Infrastructure\.Repositories;)', "`$1`r`nusing NasimHesab.WebAPI.Services;"
    $program = $program -replace '(AddScoped<IJwtTokenGenerator, JwtTokenGenerator>\(\);)', "`$1`r`nbuilder.Services.AddHttpContextAccessor();`r`nbuilder.Services.AddScoped<ICurrentUserService, CurrentUserService>();"
    [System.IO.File]::WriteAllText($programPath, $program, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: Program.cs (CurrentUserService registered)" -ForegroundColor Green
} else {
    Write-Host "SKIP: Program.cs (already patched)" -ForegroundColor Yellow
}

# 5. [Authorize] روی کنترلرهای موجود
$controllers = @(
    "src\NasimHesab.WebAPI\Controllers\AccountsController.cs",
    "src\NasimHesab.WebAPI\Controllers\JournalEntriesController.cs",
    "src\NasimHesab.WebAPI\Controllers\FiscalYearsController.cs",
    "src\NasimHesab.WebAPI\Controllers\InvoicesController.cs"
)

foreach ($ctrl in $controllers) {
    $fullPath = Join-Path $root $ctrl
    $content = [System.IO.File]::ReadAllText($fullPath)
    if ($content -notmatch "\[Authorize\]") {
        $content = $content -replace '(using Microsoft\.AspNetCore\.Mvc;)', "using Microsoft.AspNetCore.Authorization;`r`n`$1"
        $content = $content -replace '(\[ApiController\])', "[Authorize]`r`n`$1"
        [System.IO.File]::WriteAllText($fullPath, $content, [System.Text.UTF8Encoding]::new($false))
        Write-Host "OK: $ctrl ([Authorize] added)" -ForegroundColor Green
    } else {
        Write-Host "SKIP: $ctrl (already has [Authorize])" -ForegroundColor Yellow
    }
}

Write-Host ""
Write-Host "فاز ۳ اعمال شد. الان اجرا کن:" -ForegroundColor Cyan
Write-Host "  dotnet build" -ForegroundColor Cyan
