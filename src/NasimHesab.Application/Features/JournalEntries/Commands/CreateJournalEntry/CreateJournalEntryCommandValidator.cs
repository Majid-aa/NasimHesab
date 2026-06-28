using FluentValidation;

namespace NasimHesab.Application.Features.JournalEntries.Commands.CreateJournalEntry;

public class CreateJournalEntryCommandValidator : AbstractValidator<CreateJournalEntryCommand>
{
    public CreateJournalEntryCommandValidator()
    {
        RuleFor(x => x.DocumentNumber)
            .NotEmpty().WithMessage("شماره سند الزامی است.")
            .MaximumLength(50);

        RuleFor(x => x.DocumentDate)
            .NotEmpty().WithMessage("تاریخ سند الزامی است.");

        RuleFor(x => x.FiscalYearId)
            .NotEmpty().WithMessage("سال مالی الزامی است.");

        RuleFor(x => x.Lines)
            .NotEmpty().WithMessage("سند باید حداقل یک سطر داشته باشد.")
            .Must(lines => lines.Sum(l => l.Debit) == lines.Sum(l => l.Credit))
            .WithMessage("جمع بدهکار و بستانکار سند باید برابر باشند.");

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.AccountId)
                .NotEmpty().WithMessage("حساب سطر الزامی است.");

            line.RuleFor(l => l)
                .Must(l => l.Debit > 0 || l.Credit > 0)
                .WithMessage("هر سطر باید مبلغ بدهکار یا بستانکار داشته باشد.");

            line.RuleFor(l => l)
                .Must(l => !(l.Debit > 0 && l.Credit > 0))
                .WithMessage("هر سطر نمی‌تواند هم بدهکار و هم بستانکار باشد.");
        });
    }
}
