using MediatR;
using NasimHesab.Application.DTOs;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.Accounts.Queries.GetAccountsList;

public class GetAccountsListQueryHandler : IRequestHandler<GetAccountsListQuery, IReadOnlyList<AccountDto>>
{
    private readonly IAccountRepository _accountRepository;

    public GetAccountsListQueryHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<IReadOnlyList<AccountDto>> Handle(GetAccountsListQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _accountRepository.GetAllAsync();

        return accounts.Select(a => new AccountDto
        {
            Id = a.Id,
            Code = a.Code,
            Name = a.Name,
            Type = a.Type,
            Nature = a.Nature,
            IsDetailAccount = a.IsDetailAccount,
            IsActive = a.IsActive,
            ParentAccountId = a.ParentAccountId
        }).ToList();
    }
}
