using MediatR;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.Accounts.Commands.CreateAccount;

public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, Guid>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAccountCommandHandler(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        // بررسی عدم تکراری بودن کد حساب
        var existingAccount = await _accountRepository.GetByCodeAsync(request.Code);
        if (existingAccount != null)
        {
            throw new InvalidOperationException($"حسابی با کد '{request.Code}' از قبل وجود دارد.");
        }

        var account = new Account
        {
            Code = request.Code,
            Name = request.Name,
            Type = request.Type,
            Nature = request.Nature,
            IsDetailAccount = request.IsDetailAccount,
            ParentAccountId = request.ParentAccountId,
            IsActive = true
        };

        await _accountRepository.AddAsync(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return account.Id;
    }
}