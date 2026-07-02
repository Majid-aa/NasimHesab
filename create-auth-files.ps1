# اسکریپت ساخت فایل‌های فاز ۲ (Auth/CQRS)
# اجرا از ریشه‌ی پروژه: D:\Projects\NasimHesab
# دستور: .\create-auth-files.ps1

$root = $PSScriptRoot

function Write-File($path, $content) {
    $fullPath = Join-Path $root $path
    $dir = Split-Path $fullPath -Parent
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [System.IO.File]::WriteAllText($fullPath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: $path" -ForegroundColor Green
}

# 1. ITenantRepository
Write-File "src\NasimHesab.Domain\Interfaces\ITenantRepository.cs" @'
using NasimHesab.Domain.Entities.Identity;

namespace NasimHesab.Domain.Interfaces;

public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(Guid id);
    Task<Tenant> AddAsync(Tenant tenant);
    void Update(Tenant tenant);
}
'@

# 2. TenantRepository
Write-File "src\NasimHesab.Infrastructure\Repositories\TenantRepository.cs" @'
using Microsoft.EntityFrameworkCore;
using NasimHesab.Domain.Entities.Identity;
using NasimHesab.Domain.Interfaces;
using NasimHesab.Infrastructure.Data;

namespace NasimHesab.Infrastructure.Repositories;

public class TenantRepository : ITenantRepository
{
    private readonly NasimHesabDbContext _context;

    public TenantRepository(NasimHesabDbContext context)
    {
        _context = context;
    }

    public async Task<Tenant?> GetByIdAsync(Guid id)
        => await _context.Tenants.FirstOrDefaultAsync(t => t.Id == id);

    public async Task<Tenant> AddAsync(Tenant tenant)
    {
        await _context.Tenants.AddAsync(tenant);
        return tenant;
    }

    public void Update(Tenant tenant)
        => _context.Tenants.Update(tenant);
}
'@

# 3. Application IdentityResult
Write-File "src\NasimHesab.Application\Common\Models\IdentityResult.cs" @'
namespace NasimHesab.Application.Common.Models;

public class IdentityResult
{
    public bool Succeeded { get; init; }
    public Guid UserId { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];

    public static IdentityResult Success(Guid userId) => new() { Succeeded = true, UserId = userId };

    public static IdentityResult Failure(IEnumerable<string> errors) =>
        new() { Succeeded = false, Errors = errors.ToList() };
}
'@

# 4. IIdentityService
Write-File "src\NasimHesab.Application\Common\Interfaces\IIdentityService.cs" @'
using NasimHesab.Application.Common.Models;

namespace NasimHesab.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<IdentityResult> CreateUserWithRoleAsync(
        Guid tenantId,
        string fullName,
        string email,
        string phoneNumber,
        string password,
        string roleName);

    Task<UserAuthInfo?> ValidateCredentialsAsync(string email, string password);

    Task<bool> EmailExistsAsync(string email);

    Task<UserAuthInfo?> FindUserInTenantAsync(Guid userId, Guid tenantId);

    Task<IdentityResult> ChangeUserRoleAsync(Guid userId, string newRoleName);
}

public record UserAuthInfo(
    Guid UserId,
    Guid TenantId,
    string Email,
    string FullName,
    string Role);
'@

# 5. IJwtTokenGenerator
Write-File "src\NasimHesab.Application\Common\Interfaces\IJwtTokenGenerator.cs" @'
namespace NasimHesab.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) GenerateToken(Guid userId, Guid tenantId, string email, string role);
}
'@

# 6. AuthResponseDto
Write-File "src\NasimHesab.Application\DTOs\AuthResponseDto.cs" @'
namespace NasimHesab.Application.DTOs;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public Guid UserId { get; set; }
    public Guid TenantId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
'@

# 7. RegisterCommand
Write-File "src\NasimHesab.Application\Features\Auth\Commands\Register\RegisterCommand.cs" @'
using MediatR;
using NasimHesab.Application.DTOs;

namespace NasimHesab.Application.Features.Auth.Commands.Register;

public class RegisterCommand : IRequest<AuthResponseDto>
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
}
'@

# 8. RegisterCommandValidator
Write-File "src\NasimHesab.Application\Features\Auth\Commands\Register\RegisterCommandValidator.cs" @'
using FluentValidation;

namespace NasimHesab.Application.Features.Auth.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("نام و نام خانوادگی الزامی است.")
            .MaximumLength(200);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("ایمیل الزامی است.")
            .EmailAddress().WithMessage("فرمت ایمیل نامعتبر است.")
            .MaximumLength(256);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("شماره تلفن الزامی است.")
            .Matches(@"^09\d{9}$").WithMessage("فرمت شماره تلفن نامعتبر است (مثال: 09123456789).");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("رمز عبور الزامی است.")
            .MinimumLength(6).WithMessage("رمز عبور باید حداقل ۶ کاراکتر باشد.");

        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("نام شرکت/کسب‌وکار الزامی است.")
            .MaximumLength(300);
    }
}
'@

# 9. RegisterCommandHandler
Write-File "src\NasimHesab.Application\Features\Auth\Commands\Register\RegisterCommandHandler.cs" @'
using MediatR;
using NasimHesab.Application.Common.Interfaces;
using NasimHesab.Application.DTOs;
using NasimHesab.Domain.Entities.Identity;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    private const string InitialRole = "TenantAdmin";

    public RegisterCommandHandler(
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork,
        IIdentityService identityService,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
        _identityService = identityService;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _identityService.EmailExistsAsync(request.Email))
            throw new InvalidOperationException("کاربری با این ایمیل قبلاً ثبت‌نام کرده است.");

        var tenant = new Tenant
        {
            Name = request.FullName,
            CompanyName = request.CompanyName
        };

        await _tenantRepository.AddAsync(tenant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var userResult = await _identityService.CreateUserWithRoleAsync(
            tenant.Id,
            request.FullName,
            request.Email,
            request.PhoneNumber,
            request.Password,
            InitialRole);

        if (!userResult.Succeeded)
        {
            tenant.IsActive = false;
            _tenantRepository.Update(tenant);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw new InvalidOperationException("ساخت کاربر ناموفق بود: " + string.Join(", ", userResult.Errors));
        }

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(
            userResult.UserId, tenant.Id, request.Email, InitialRole);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = userResult.UserId,
            TenantId = tenant.Id,
            Email = request.Email,
            FullName = request.FullName,
            Role = InitialRole
        };
    }
}
'@

# 10. LoginCommand
Write-File "src\NasimHesab.Application\Features\Auth\Commands\Login\LoginCommand.cs" @'
using MediatR;
using NasimHesab.Application.DTOs;

namespace NasimHesab.Application.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<AuthResponseDto>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
'@

# 11. LoginCommandValidator
Write-File "src\NasimHesab.Application\Features\Auth\Commands\Login\LoginCommandValidator.cs" @'
using FluentValidation;

namespace NasimHesab.Application.Features.Auth.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("ایمیل الزامی است.")
            .EmailAddress().WithMessage("فرمت ایمیل نامعتبر است.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("رمز عبور الزامی است.");
    }
}
'@

# 12. LoginCommandHandler
Write-File "src\NasimHesab.Application\Features\Auth\Commands\Login\LoginCommandHandler.cs" @'
using MediatR;
using NasimHesab.Application.Common.Interfaces;
using NasimHesab.Application.DTOs;

namespace NasimHesab.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginCommandHandler(IIdentityService identityService, IJwtTokenGenerator jwtTokenGenerator)
    {
        _identityService = identityService;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var userInfo = await _identityService.ValidateCredentialsAsync(request.Email, request.Password);

        if (userInfo is null)
            throw new UnauthorizedAccessException("ایمیل یا رمز عبور نادرست است.");

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(
            userInfo.UserId, userInfo.TenantId, userInfo.Email, userInfo.Role);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = userInfo.UserId,
            TenantId = userInfo.TenantId,
            Email = userInfo.Email,
            FullName = userInfo.FullName,
            Role = userInfo.Role
        };
    }
}
'@

# 13. IdentityService
Write-File "src\NasimHesab.Infrastructure\Identity\IdentityService.cs" @'
using Microsoft.AspNetCore.Identity;
using NasimHesab.Application.Common.Interfaces;
using NasimHesab.Application.Common.Models;

namespace NasimHesab.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Application.Common.Models.IdentityResult> CreateUserWithRoleAsync(
        Guid tenantId, string fullName, string email, string phoneNumber, string password, string roleName)
    {
        var user = new ApplicationUser
        {
            TenantId = tenantId,
            FullName = fullName,
            Email = email,
            UserName = email,
            PhoneNumber = phoneNumber
        };

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
            return Application.Common.Models.IdentityResult.Failure(createResult.Errors.Select(e => e.Description));

        var roleResult = await _userManager.AddToRoleAsync(user, roleName);
        if (!roleResult.Succeeded)
            return Application.Common.Models.IdentityResult.Failure(roleResult.Errors.Select(e => e.Description));

        return Application.Common.Models.IdentityResult.Success(user.Id);
    }

    public async Task<UserAuthInfo?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || !user.IsActive) return null;

        if (!await _userManager.CheckPasswordAsync(user, password)) return null;

        var roles = await _userManager.GetRolesAsync(user);
        return new UserAuthInfo(user.Id, user.TenantId, user.Email ?? email, user.FullName, roles.FirstOrDefault() ?? string.Empty);
    }

    public async Task<bool> EmailExistsAsync(string email)
        => await _userManager.FindByEmailAsync(email) is not null;

    public async Task<UserAuthInfo?> FindUserInTenantAsync(Guid userId, Guid tenantId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null || user.TenantId != tenantId) return null;

        var roles = await _userManager.GetRolesAsync(user);
        return new UserAuthInfo(user.Id, user.TenantId, user.Email ?? string.Empty, user.FullName, roles.FirstOrDefault() ?? string.Empty);
    }

    public async Task<Application.Common.Models.IdentityResult> ChangeUserRoleAsync(Guid userId, string newRoleName)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Application.Common.Models.IdentityResult.Failure(["کاربر یافت نشد."]);

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
                return Application.Common.Models.IdentityResult.Failure(removeResult.Errors.Select(e => e.Description));
        }

        var addResult = await _userManager.AddToRoleAsync(user, newRoleName);
        if (!addResult.Succeeded)
            return Application.Common.Models.IdentityResult.Failure(addResult.Errors.Select(e => e.Description));

        return Application.Common.Models.IdentityResult.Success(user.Id);
    }
}
'@

# 14. JwtTokenGenerator
Write-File "src\NasimHesab.Infrastructure\Identity\JwtTokenGenerator.cs" @'
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NasimHesab.Application.Common.Interfaces;

namespace NasimHesab.Infrastructure.Identity;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime ExpiresAt) GenerateToken(Guid userId, Guid tenantId, string email, string role)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var signingKey = jwtSection["SigningKey"]
            ?? throw new InvalidOperationException("Jwt:SigningKey در تنظیمات یافت نشد.");
        var expiryMinutes = jwtSection.GetValue<int?>("ExpiryMinutes") ?? 120;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new("UserId", userId.ToString()),
            new("TenantId", tenantId.ToString()),
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
'@

# 15. AuthController
Write-File "src\NasimHesab.WebAPI\Controllers\AuthController.cs" @'
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NasimHesab.Application.Features.Auth.Commands.Login;
using NasimHesab.Application.Features.Auth.Commands.Register;

namespace NasimHesab.WebAPI.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}
'@

# 16. Infrastructure.csproj - add JWT packages
$csprojPath = Join-Path $root "src\NasimHesab.Infrastructure\NasimHesab.Infrastructure.csproj"
$csproj = [System.IO.File]::ReadAllText($csprojPath)
if ($csproj -notmatch "Microsoft.IdentityModel.Tokens") {
    $csproj = $csproj -replace '(<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore"[^/]*/>\s*)', @'
$1    <PackageReference Include="Microsoft.IdentityModel.Tokens" Version="8.16.0" />
    <PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="8.16.0" />
'@
    [System.IO.File]::WriteAllText($csprojPath, $csproj, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: Infrastructure.csproj (JWT packages added)" -ForegroundColor Green
} else {
    Write-Host "SKIP: Infrastructure.csproj (JWT packages already present)" -ForegroundColor Yellow
}

# 17. Program.cs - add using, 3 AddScoped, and seeder
$programPath = Join-Path $root "src\NasimHesab.WebAPI\Program.cs"
$program = [System.IO.File]::ReadAllText($programPath)

if ($program -notmatch "IIdentityService") {
    # add using
    $program = $program -replace '(using NasimHesab\.Infrastructure\.Data;)', "using NasimHesab.Application.Common.Interfaces;`r`n`$1"
    # add 3 scoped services
    $program = $program -replace '(AddScoped<IFiscalYearRepository, FiscalYearRepository>\(\);)', @'
$1
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
'@
    # add seeder call after builder.Build()
    $program = $program -replace '(var app = builder\.Build\(\);)', @'
$1

using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedRolesAsync(scope.ServiceProvider);
}
'@
    [System.IO.File]::WriteAllText($programPath, $program, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: Program.cs (using + DI + seeder added)" -ForegroundColor Green
} else {
    Write-Host "SKIP: Program.cs (already patched)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "همه فایل‌ها ساخته شدند. الان اجرا کن:" -ForegroundColor Cyan
Write-Host "  dotnet build" -ForegroundColor Cyan
