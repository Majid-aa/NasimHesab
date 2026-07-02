using MediatR;
using NasimHesab.Application.Common.Interfaces;
using NasimHesab.Application.DTOs;
using NasimHesab.Domain.Entities.Identity;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    private const string InitialRole = "TenantAdmin";

    public RegisterCommandHandler(
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork,
        IIdentityService identityService,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
        _identityService = identityService;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _identityService.EmailExistsAsync(request.Email))
            throw new InvalidOperationException("Ú©Ø§Ø±Ø¨Ø±ÛŒ Ø¨Ø§ Ø§ÛŒÙ† Ø§ÛŒÙ…ÛŒÙ„ Ù‚Ø¨Ù„Ø§Ù‹ Ø«Ø¨Øªâ€ŒÙ†Ø§Ù… Ú©Ø±Ø¯Ù‡ Ø§Ø³Øª.");

        var tenant = new Tenant
        {
            Name = request.FullName,
            CompanyName = request.CompanyName
        };

        await _tenantRepository.AddAsync(tenant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var userResult = await _identityService.CreateUserWithRoleAsync(
            tenant.Id,
            request.FullName,
            request.Email,
            request.PhoneNumber,
            request.Password,
            InitialRole);

        if (!userResult.Succeeded)
        {
            tenant.IsActive = false;
            _tenantRepository.Update(tenant);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw new InvalidOperationException("Ø³Ø§Ø®Øª Ú©Ø§Ø±Ø¨Ø± Ù†Ø§Ù…ÙˆÙÙ‚ Ø¨ÙˆØ¯: " + string.Join(", ", userResult.Errors));
        }

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(
            userResult.UserId, tenant.Id, request.Email, InitialRole);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = userResult.UserId,
            TenantId = tenant.Id,
            Email = request.Email,
            FullName = request.FullName,
            Role = InitialRole
        };
    }
}