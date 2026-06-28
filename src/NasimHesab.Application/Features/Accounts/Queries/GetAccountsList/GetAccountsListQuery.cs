using MediatR;
using NasimHesab.Application.DTOs;

namespace NasimHesab.Application.Features.Accounts.Queries.GetAccountsList;

public class GetAccountsListQuery : IRequest<IReadOnlyList<AccountDto>>
{
}
