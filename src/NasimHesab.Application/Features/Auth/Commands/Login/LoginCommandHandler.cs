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
            throw new UnauthorizedAccessException("Ø§ÛŒÙ…ÛŒÙ„ ÛŒØ§ Ø±Ù…Ø² Ø¹Ø¨ÙˆØ± Ù†Ø§Ø¯Ø±Ø³Øª Ø§Ø³Øª.");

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