using MediatR;

namespace NasimHesab.Application.Features.Accounts.Commands.DeleteAccount;

public class DeleteAccountCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
