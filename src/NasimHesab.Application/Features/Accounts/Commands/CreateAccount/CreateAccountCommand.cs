using MediatR;
using NasimHesab.Domain.Enums;

namespace NasimHesab.Application.Features.Accounts.Commands.CreateAccount;

public class CreateAccountCommand : IRequest<Guid>
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public AccountNature Nature { get; set; }
    public bool IsDetailAccount { get; set; }
    public Guid? ParentAccountId { get; set; }
}