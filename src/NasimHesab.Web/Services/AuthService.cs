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
                return (false, err?.Message ?? "login failed");
            }
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result is null) return (false, "empty response");
            await _authStateProvider.MarkUserAsAuthenticated(result.Token);
            TokenStore.Token = result.Token;
            return (true, null);
        }
        catch
        {
            return (false, "connection error");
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
                return (false, err?.Message ?? "register failed");
            }
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result is null) return (false, "empty response");
            await _authStateProvider.MarkUserAsAuthenticated(result.Token);
            TokenStore.Token = result.Token;
            return (true, null);
        }
        catch
        {
            return (false, "connection error");
        }
    }

    public async Task LogoutAsync()
    {
        await _authStateProvider.MarkUserAsLoggedOut();
    }

    private record ErrorResponse(string? Message);
}