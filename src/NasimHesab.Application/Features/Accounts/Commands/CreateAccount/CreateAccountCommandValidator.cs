using FluentValidation;

namespace NasimHesab.Application.Features.Accounts.Commands.CreateAccount;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("کد حساب الزامی است.")
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("عنوان حساب الزامی است.")
            .MaximumLength(200);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("نوع حساب نامعتبر است.");

        RuleFor(x => x.Nature)
            .IsInEnum().WithMessage("ماهیت حساب نامعتبر است.");
    }
}