$root = $PSScriptRoot

function Write-File($path, $content) {
    $fullPath = Join-Path $root $path
    $dir = Split-Path $fullPath -Parent
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [System.IO.File]::WriteAllText($fullPath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: $path" -ForegroundColor Green
}

# 1. JwtAuthenticationStateProvider
Write-File "src\NasimHesab.Web\Auth\JwtAuthenticationStateProvider.cs" @'
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

namespace NasimHesab.Web.Auth;

public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly ILocalStorageService _localStorage;
    private static readonly AuthenticationState Anonymous =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    public JwtAuthenticationStateProvider(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var token = await _localStorage.GetItemAsStringAsync("auth_token");
            if (string.IsNullOrWhiteSpace(token))
                return Anonymous;

            var claims = ParseClaimsFromJwt(token);
            if (claims is null)
                return Anonymous;

            var expClaim = claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp);
            if (expClaim is not null && long.TryParse(expClaim.Value, out var expSeconds))
            {
                var expTime = DateTimeOffset.FromUnixTimeSeconds(expSeconds);
                if (expTime < DateTimeOffset.UtcNow)
                {
                    await _localStorage.RemoveItemAsync("auth_token");
                    return Anonymous;
                }
            }

            var identity = new ClaimsIdentity(claims, "jwt");
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        catch
        {
            return Anonymous;
        }
    }

    public async Task MarkUserAsAuthenticated(string token)
    {
        await _localStorage.SetItemAsStringAsync("auth_token", token);
        var claims = ParseClaimsFromJwt(token);
        var identity = new ClaimsIdentity(claims, "jwt");
        var user = new ClaimsPrincipal(identity);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    public async Task MarkUserAsLoggedOut()
    {
        await _localStorage.RemoveItemAsync("auth_token");
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    private static IEnumerable<Claim>? ParseClaimsFromJwt(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.Claims;
        }
        catch
        {
            return null;
        }
    }
}
'@

# 2. AuthTokenHandler
Write-File "src\NasimHesab.Web\Auth\AuthTokenHandler.cs" @'
using Blazored.LocalStorage;

namespace NasimHesab.Web.Auth;

public class AuthTokenHandler : DelegatingHandler
{
    private readonly ILocalStorageService _localStorage;

    public AuthTokenHandler(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _localStorage.GetItemAsStringAsync("auth_token");
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        return await base.SendAsync(request, cancellationToken);
    }
}
'@

# 3. AuthService
Write-File "src\NasimHesab.Web\Services\AuthService.cs" @'
using System.Net.Http.Json;
using NasimHesab.Application.DTOs;
using NasimHesab.Web.Auth;

namespace NasimHesab.Web.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly JwtAuthenticationStateProvider _authStateProvider;

    public AuthService(IHttpClientFactory httpClientFactory, JwtAuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClientFactory.CreateClient("NasimHesabAPI");
        _authStateProvider = authStateProvider;
    }

    public async Task<(bool Success, string? Error)> LoginAsync(string email, string password)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/v1/auth/login", new { email, password });
            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (false, err?.Message ?? "ایمیل یا رمز عبور نادرست است.");
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result is null) return (false, "خطا در دریافت پاسخ سرور.");

            await _authStateProvider.MarkUserAsAuthenticated(result.Token);
            return (true, null);
        }
        catch
        {
            return (false, "خطا در ارتباط با سرور.");
        }
    }

    public async Task<(bool Success, string? Error)> RegisterAsync(
        string fullName, string email, string phoneNumber, string password, string companyName)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/v1/auth/register", new
            {
                fullName, email, phoneNumber, password, companyName
            });

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (false, err?.Message ?? "خطا در ثبت‌نام.");
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result is null) return (false, "خطا در دریافت پاسخ سرور.");

            await _authStateProvider.MarkUserAsAuthenticated(result.Token);
            return (true, null);
        }
        catch
        {
            return (false, "خطا در ارتباط با سرور.");
        }
    }

    public async Task LogoutAsync()
    {
        await _authStateProvider.MarkUserAsLoggedOut();
    }

    private record ErrorResponse(string? Message);
}
'@

# 4. Program.cs
Write-File "src\NasimHesab.Web\Program.cs" @'
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor.Services;
using NasimHesab.Web.Auth;
using NasimHesab.Web.Components;
using NasimHesab.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();
builder.Services.AddBlazoredLocalStorage();

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthenticationStateProvider>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddTransient<AuthTokenHandler>();

builder.Services.AddHttpClient("NasimHesabAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7071/");
}).AddHttpMessageHandler<AuthTokenHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
'@

Write-Host ""
Write-Host "تمام. الان اجرا کن: dotnet build" -ForegroundColor Cyan
