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