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

    Task<List<UserAuthInfo>> GetUsersInTenantAsync(Guid tenantId);
}

public record UserAuthInfo(
    Guid UserId,
    Guid TenantId,
    string Email,
    string FullName,
    string Role);