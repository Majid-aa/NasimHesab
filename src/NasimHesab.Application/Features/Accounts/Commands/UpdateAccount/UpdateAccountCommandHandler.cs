using MediatR;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.Accounts.Commands.UpdateAccount;

public class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand, bool>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAccountCommandHandler(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(request.Id);
        if (account == null)
            throw new InvalidOperationException($"حسابی با شناسه '{request.Id}' یافت نشد.");

        account.Name = request.Name;
        account.Type = request.Type;
        account.Nature = request.Nature;
        account.IsDetailAccount = request.IsDetailAccount;
        account.IsActive = request.IsActive;
        account.UpdatedAt = DateTime.UtcNow;

        _accountRepository.Update(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
