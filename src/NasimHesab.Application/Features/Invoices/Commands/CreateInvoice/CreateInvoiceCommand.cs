using MediatR;
using NasimHesab.Domain.Entities.Commercial;

namespace NasimHesab.Application.Features.Invoices.Commands.CreateInvoice;

public class CreateInvoiceItemRequest
{
    public string ItemName { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "عدد";
    public string? Description { get; set; }
}

public class CreateInvoiceCommand : IRequest<Guid>
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public InvoiceType Type { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public decimal TaxAmount { get; set; }
    public string? Description { get; set; }
    public List<CreateInvoiceItemRequest> Items { get; set; } = new();
}
