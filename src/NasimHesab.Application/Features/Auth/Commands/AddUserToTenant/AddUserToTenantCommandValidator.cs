using FluentValidation;

namespace NasimHesab.Application.Features.Auth.Commands.AddUserToTenant;

public class AddUserToTenantCommandValidator : AbstractValidator<AddUserToTenantCommand>
{
    private static readonly string[] ValidRoles = ["TenantAdmin", "Accountant", "Viewer"];

    public AddUserToTenantCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^09\d{9}$");
        RuleFor(x => x.Role).NotEmpty().Must(r => ValidRoles.Contains(r));
    }
}