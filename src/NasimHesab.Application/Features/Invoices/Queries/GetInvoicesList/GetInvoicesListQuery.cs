using MediatR;
using NasimHesab.Application.DTOs;

namespace NasimHesab.Application.Features.Invoices.Queries.GetInvoicesList;

public class GetInvoicesListQuery : IRequest<IReadOnlyList<InvoiceDto>>
{
}
