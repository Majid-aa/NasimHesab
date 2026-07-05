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