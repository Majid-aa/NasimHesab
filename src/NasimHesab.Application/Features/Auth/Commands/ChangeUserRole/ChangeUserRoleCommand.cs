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