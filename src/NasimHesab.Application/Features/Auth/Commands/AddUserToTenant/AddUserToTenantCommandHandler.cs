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