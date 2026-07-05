$root = $PSScriptRoot

function Write-File($path, $content) {
    $fullPath = Join-Path $root $path
    $dir = Split-Path $fullPath -Parent
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [System.IO.File]::WriteAllText($fullPath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: $path" -ForegroundColor Green
}

# 1. AddUserToTenantCommand
Write-File "src\NasimHesab.Application\Features\Auth\Commands\AddUserToTenant\AddUserToTenantCommand.cs" @'
using MediatR;

namespace NasimHesab.Application.Features.Auth.Commands.AddUserToTenant;

public class AddUserToTenantCommand : IRequest<AddUserToTenantResult>
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class AddUserToTenantResult
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TemporaryPassword { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
'@

# 2. AddUserToTenantCommandValidator
Write-File "src\NasimHesab.Application\Features\Auth\Commands\AddUserToTenant\AddUserToTenantCommandValidator.cs" @'
using FluentValidation;

namespace NasimHesab.Application.Features.Auth.Commands.AddUserToTenant;

public class AddUserToTenantCommandValidator : AbstractValidator<AddUserToTenantCommand>
{
    private static readonly string[] ValidRoles = ["TenantAdmin", "Accountant", "Viewer"];

    public AddUserToTenantCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^09\d{9}$");
        RuleFor(x => x.Role).NotEmpty().Must(r => ValidRoles.Contains(r));
    }
}
'@

# 3. AddUserToTenantCommandHandler
Write-File "src\NasimHesab.Application\Features\Auth\Commands\AddUserToTenant\AddUserToTenantCommandHandler.cs" @'
using MediatR;
using NasimHesab.Application.Common.Interfaces;

namespace NasimHesab.Application.Features.Auth.Commands.AddUserToTenant;

public class AddUserToTenantCommandHandler : IRequestHandler<AddUserToTenantCommand, AddUserToTenantResult>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public AddUserToTenantCommandHandler(
        IIdentityService identityService,
        ICurrentUserService currentUserService)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
    }

    public async Task<AddUserToTenantResult> Handle(
        AddUserToTenantCommand request, CancellationToken cancellationToken)
    {
        if (await _identityService.EmailExistsAsync(request.Email))
            throw new InvalidOperationException("User with this email already exists.");

        var tempPassword = GenerateTemporaryPassword();

        var result = await _identityService.CreateUserWithRoleAsync(
            _currentUserService.TenantId,
            request.FullName,
            request.Email,
            request.PhoneNumber,
            tempPassword,
            request.Role);

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors));

        return new AddUserToTenantResult
        {
            UserId = result.UserId,
            FullName = request.FullName,
            Email = request.Email,
            TemporaryPassword = tempPassword,
            Role = request.Role
        };
    }

    private static string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 8).Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
'@

# 4. ChangeUserRoleCommand
Write-File "src\NasimHesab.Application\Features\Auth\Commands\ChangeUserRole\ChangeUserRoleCommand.cs" @'
using MediatR;
using NasimHesab.Application.Common.Interfaces;

namespace NasimHesab.Application.Features.Auth.Commands.ChangeUserRole;

public class ChangeUserRoleCommand : IRequest
{
    public Guid UserId { get; set; }
    public string NewRole { get; set; } = string.Empty;
}

public class ChangeUserRoleCommandHandler : IRequestHandler<ChangeUserRoleCommand>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public ChangeUserRoleCommandHandler(
        IIdentityService identityService,
        ICurrentUserService currentUserService)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
    }

    public async Task Handle(ChangeUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.FindUserInTenantAsync(
            request.UserId, _currentUserService.TenantId);

        if (user is null)
            throw new InvalidOperationException("User not found in this tenant.");

        var result = await _identityService.ChangeUserRoleAsync(request.UserId, request.NewRole);

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors));
    }
}
'@

# 5. GetUsersInTenantQuery
Write-File "src\NasimHesab.Application\Features\Auth\Queries\GetUsersInTenant\GetUsersInTenantQuery.cs" @'
using MediatR;
using NasimHesab.Application.Common.Interfaces;

namespace NasimHesab.Application.Features.Auth.Queries.GetUsersInTenant;

public class GetUsersInTenantQuery : IRequest<List<TenantUserDto>> { }

public class TenantUserDto
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class GetUsersInTenantQueryHandler : IRequestHandler<GetUsersInTenantQuery, List<TenantUserDto>>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetUsersInTenantQueryHandler(
        IIdentityService identityService,
        ICurrentUserService currentUserService)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
    }

    public async Task<List<TenantUserDto>> Handle(
        GetUsersInTenantQuery request, CancellationToken cancellationToken)
    {
        var users = await _identityService.GetUsersInTenantAsync(_currentUserService.TenantId);

        return users.Select(u => new TenantUserDto
        {
            UserId = u.UserId,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.Role
        }).ToList();
    }
}
'@

# 6. IIdentityService - add GetUsersInTenantAsync
$iIdentityPath = Join-Path $root "src\NasimHesab.Application\Common\Interfaces\IIdentityService.cs"
$content = [System.IO.File]::ReadAllText($iIdentityPath)
if ($content -notmatch "GetUsersInTenantAsync") {
    $content = $content -replace "(Task<IdentityResult> ChangeUserRoleAsync\(Guid userId, string newRoleName\);)", '$1

    Task<List<UserAuthInfo>> GetUsersInTenantAsync(Guid tenantId);'
    [System.IO.File]::WriteAllText($iIdentityPath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: IIdentityService.cs (GetUsersInTenantAsync added)" -ForegroundColor Green
} else {
    Write-Host "SKIP: IIdentityService.cs" -ForegroundColor Yellow
}

# 7. IdentityService - add GetUsersInTenantAsync implementation
$identityServicePath = Join-Path $root "src\NasimHesab.Infrastructure\Identity\IdentityService.cs"
$content = [System.IO.File]::ReadAllText($identityServicePath)
if ($content -notmatch "GetUsersInTenantAsync") {
    $newMethod = @'

    public async Task<List<UserAuthInfo>> GetUsersInTenantAsync(Guid tenantId)
    {
        var users = _userManager.Users.Where(u => u.TenantId == tenantId).ToList();
        var result = new List<UserAuthInfo>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new UserAuthInfo(
                user.Id, user.TenantId,
                user.Email ?? string.Empty,
                user.FullName,
                roles.FirstOrDefault() ?? string.Empty));
        }
        return result;
    }
}
'@
    $content = $content -replace '(\s*}\s*)$', $newMethod
    [System.IO.File]::WriteAllText($identityServicePath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: IdentityService.cs (GetUsersInTenantAsync added)" -ForegroundColor Green
} else {
    Write-Host "SKIP: IdentityService.cs" -ForegroundColor Yellow
}

# 8. UsersController
Write-File "src\NasimHesab.WebAPI\Controllers\UsersController.cs" @'
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NasimHesab.Application.Features.Auth.Commands.AddUserToTenant;
using NasimHesab.Application.Features.Auth.Commands.ChangeUserRole;
using NasimHesab.Application.Features.Auth.Queries.GetUsersInTenant;

namespace NasimHesab.WebAPI.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = "TenantAdminOnly")]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _mediator.Send(new GetUsersInTenantQuery());
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "TenantAdminOnly")]
    public async Task<IActionResult> AddUser([FromBody] AddUserToTenantCommand command)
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

    [HttpPut("{userId}/role")]
    [Authorize(Policy = "TenantAdminOnly")]
    public async Task<IActionResult> ChangeRole(Guid userId, [FromBody] ChangeRoleRequest request)
    {
        try
        {
            await _mediator.Send(new ChangeUserRoleCommand { UserId = userId, NewRole = request.NewRole });
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public record ChangeRoleRequest(string NewRole);
'@

# 9. Users.razor page
Write-File "src\NasimHesab.Web\Components\Pages\Users\Users.razor" @'
@page "/users"
@attribute [Authorize(Roles = "TenantAdmin")]
@using System.Net.Http.Json
@inject IHttpClientFactory HttpClientFactory
@inject ISnackbar Snackbar

<PageTitle>User Management</PageTitle>

<MudText Typo="Typo.h5" Class="mb-4">User Management</MudText>

<MudPaper Class="pa-4 mb-4" Elevation="1">
    <MudText Typo="Typo.subtitle1" Class="mb-3">Add New User</MudText>
    <MudGrid>
        <MudItem xs="12" sm="6">
            <MudTextField @bind-Value="_newUser.FullName" Label="Full Name" Variant="Variant.Outlined" />
        </MudItem>
        <MudItem xs="12" sm="6">
            <MudTextField @bind-Value="_newUser.Email" Label="Email" Variant="Variant.Outlined" />
        </MudItem>
        <MudItem xs="12" sm="6">
            <MudTextField @bind-Value="_newUser.PhoneNumber" Label="Phone (09xxxxxxxxx)" Variant="Variant.Outlined" />
        </MudItem>
        <MudItem xs="12" sm="6">
            <MudSelect @bind-Value="_newUser.Role" Label="Role" Variant="Variant.Outlined">
                <MudSelectItem Value="@("TenantAdmin")">TenantAdmin</MudSelectItem>
                <MudSelectItem Value="@("Accountant")">Accountant</MudSelectItem>
                <MudSelectItem Value="@("Viewer")">Viewer</MudSelectItem>
            </MudSelect>
        </MudItem>
        <MudItem xs="12">
            <MudButton Variant="Variant.Filled" Color="Color.Primary"
                       OnClick="AddUser" Disabled="_adding">
                Add User
            </MudButton>
        </MudItem>
    </MudGrid>

    @if (!string.IsNullOrEmpty(_tempPassword))
    {
        <MudAlert Severity="Severity.Success" Class="mt-3">
            User created. Temporary password: <strong>@_tempPassword</strong>
        </MudAlert>
    }
</MudPaper>

<MudTable Items="_users" Loading="_loading" Hover="true" Elevation="1">
    <HeaderContent>
        <MudTh>Full Name</MudTh>
        <MudTh>Email</MudTh>
        <MudTh>Role</MudTh>
        <MudTh>Change Role</MudTh>
    </HeaderContent>
    <RowTemplate>
        <MudTd>@context.FullName</MudTd>
        <MudTd>@context.Email</MudTd>
        <MudTd>
            <MudChip T="string" Size="Size.Small" Color="Color.Primary">@context.Role</MudChip>
        </MudTd>
        <MudTd>
            <MudSelect Value="@context.Role"
                       ValueChanged="@((string r) => ChangeRole(context.UserId, r))"
                       Variant="Variant.Outlined" Dense="true" Style="min-width:140px">
                <MudSelectItem Value="@("TenantAdmin")">TenantAdmin</MudSelectItem>
                <MudSelectItem Value="@("Accountant")">Accountant</MudSelectItem>
                <MudSelectItem Value="@("Viewer")">Viewer</MudSelectItem>
            </MudSelect>
        </MudTd>
    </RowTemplate>
</MudTable>

@code {
    private List<TenantUserDto> _users = [];
    private bool _loading = true;
    private bool _adding;
    private string _tempPassword = string.Empty;
    private AddUserModel _newUser = new();
    private HttpClient _http = default!;

    protected override async Task OnInitializedAsync()
    {
        _http = HttpClientFactory.CreateClient("NasimHesabAPI");
        await LoadUsers();
    }

    private async Task LoadUsers()
    {
        _loading = true;
        try
        {
            var result = await _http.GetFromJsonAsync<List<TenantUserDto>>("api/v1/users");
            _users = result ?? [];
        }
        catch { Snackbar.Add("Error loading users", Severity.Error); }
        _loading = false;
    }

    private async Task AddUser()
    {
        _adding = true;
        _tempPassword = string.Empty;
        try
        {
            var response = await _http.PostAsJsonAsync("api/v1/users", _newUser);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AddUserResult>();
                _tempPassword = result?.TemporaryPassword ?? string.Empty;
                _newUser = new();
                await LoadUsers();
                Snackbar.Add("User added successfully", Severity.Success);
            }
            else { Snackbar.Add("Error adding user", Severity.Error); }
        }
        catch { Snackbar.Add("Connection error", Severity.Error); }
        _adding = false;
    }

    private async Task ChangeRole(Guid userId, string newRole)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/v1/users/{userId}/role",
                new { NewRole = newRole });
            if (response.IsSuccessStatusCode)
            {
                await LoadUsers();
                Snackbar.Add("Role changed", Severity.Success);
            }
        }
        catch { Snackbar.Add("Error changing role", Severity.Error); }
    }

    private class AddUserModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Role { get; set; } = "Accountant";
    }

    private class TenantUserDto
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    private class AddUserResult
    {
        public string TemporaryPassword { get; set; } = string.Empty;
    }
}
'@

# 10. Add /users link to MainLayout NavMenu
$mainLayoutPath = Join-Path $root "src\NasimHesab.Web\Components\Layout\MainLayout.razor"
$content = [System.IO.File]::ReadAllText($mainLayoutPath)
if ($content -notmatch '"/users"') {
    $content = $content -replace '(</MudNavMenu>)', '            <MudNavLink Href="/users" Icon="@Icons.Material.Filled.People">
                User Management
            </MudNavLink>
        $1'
    [System.IO.File]::WriteAllText($mainLayoutPath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: MainLayout.razor (users link added)" -ForegroundColor Green
} else {
    Write-Host "SKIP: MainLayout.razor" -ForegroundColor Yellow
}

Write-Host "Done. Run: dotnet build" -ForegroundColor Cyan
