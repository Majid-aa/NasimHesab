using MediatR;
using NasimHesab.Application.DTOs;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.Invoices.Queries.GetInvoicesList;

public class GetInvoicesListQueryHandler : IRequestHandler<GetInvoicesListQuery, IReadOnlyList<InvoiceDto>>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public GetInvoicesListQueryHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<IReadOnlyList<InvoiceDto>> Handle(GetInvoicesListQuery request, CancellationToken cancellationToken)
    {
        var invoices = await _invoiceRepository.GetAllAsync();

        return invoices.Select(inv => new InvoiceDto
        {
            Id = inv.Id,
            InvoiceNumber = inv.InvoiceNumber,
            InvoiceDate = inv.InvoiceDate,
            Type = inv.Type,
            Status = inv.Status,
            CustomerName = inv.CustomerName,
            CustomerPhone = inv.CustomerPhone,
            TotalAmount = inv.TotalAmount,
            TaxAmount = inv.TaxAmount,
            NetAmount = inv.NetAmount,
            Description = inv.Description
        }).OrderByDescending(i => i.InvoiceDate).ToList();
    }
}
