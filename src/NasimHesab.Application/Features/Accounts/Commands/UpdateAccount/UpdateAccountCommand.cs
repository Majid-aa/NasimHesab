using MediatR;
using NasimHesab.Domain.Enums;

namespace NasimHesab.Application.Features.Accounts.Commands.UpdateAccount;

public class UpdateAccountCommand : IRequest<bool>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public AccountNature Nature { get; set; }
    public bool IsDetailAccount { get; set; }
    public bool IsActive { get; set; }
}
