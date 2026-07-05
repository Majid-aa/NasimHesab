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
            return Application.Common.Models.IdentityResult.Failure(["Ú©Ø§Ø±Ø¨Ø± ÛŒØ§ÙØª Ù†Ø´Ø¯."]);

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