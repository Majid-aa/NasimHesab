using MediatR;
using NasimHesab.Application.Common;
using NasimHesab.Domain.Entities.Commercial;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.Invoices.Commands.CreateInvoice;

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, Guid>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly IFiscalYearRepository _fiscalYearRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInvoiceCommandHandler(
        IInvoiceRepository invoiceRepository,
        IJournalEntryRepository journalEntryRepository,
        IFiscalYearRepository fiscalYearRepository,
        IUnitOfWork unitOfWork)
    {
        _invoiceRepository = invoiceRepository;
        _journalEntryRepository = journalEntryRepository;
        _fiscalYearRepository = fiscalYearRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        decimal totalAmount = request.Items.Sum(i => i.UnitPrice * i.Quantity);
        decimal netAmount = totalAmount + request.TaxAmount;

        var invoice = new Invoice
        {
            InvoiceNumber = request.InvoiceNumber,
            InvoiceDate = request.InvoiceDate,
            Type = request.Type,
            Status = InvoiceStatus.Confirmed,
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            TotalAmount = totalAmount,
            TaxAmount = request.TaxAmount,
            NetAmount = netAmount,
            Description = request.Description
        };

        foreach (var item in request.Items)
        {
            invoice.Items.Add(new InvoiceItem
            {
                ItemName = item.ItemName,
                ItemCode = item.ItemCode,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                Unit = item.Unit,
                Description = item.Description
            });
        }

        await _invoiceRepository.AddAsync(invoice);

        // ???? ??? ???????? ??????
        var fiscalYear = await _fiscalYearRepository.GetCurrentFiscalYearAsync();
        if (fiscalYear == null)
            throw new InvalidOperationException("??? ???? ???? ???? ???. ????? ????? ?? ??? ???? ???? ????? ????.");

        var journalEntry = BuildJournalEntry(invoice, fiscalYear.Id);
        await _journalEntryRepository.AddAsync(journalEntry);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return invoice.Id;
    }

    private static JournalEntry BuildJournalEntry(Invoice invoice, Guid fiscalYearId)
    {
        var journalEntry = new JournalEntry
        {
            DocumentNumber = $"AUTO-{invoice.InvoiceNumber}",
            DocumentDate = invoice.InvoiceDate,
            Type = JournalEntryType.Automatic,
            Status = JournalEntryStatus.Approved,
            FiscalYearId = fiscalYearId,
            Description = $"??? ?????? ?????? {invoice.InvoiceNumber} - {invoice.CustomerName}"
        };

        if (invoice.Type == InvoiceType.Sale)
        {
            // ??????: ?????/???????? ?? ???? ?? (???? ??????)
            journalEntry.Lines.Add(new JournalEntryLine
            {
                AccountId = AccountingConstants.CashAndReceivablesAccountId,
                Debit = invoice.NetAmount,
                Credit = 0,
                Description = "???? ???? ?? " + invoice.CustomerName
            });

            // ????????: ???? ?? ???? ?? ????? (???? ??????)
            journalEntry.Lines.Add(new JournalEntryLine
            {
                AccountId = AccountingConstants.SalesRevenueAccountId,
                Debit = 0,
                Credit = invoice.TotalAmount,
                Description = "???? ???? ?? " + invoice.CustomerName
            });

            // ????????: ?????? (?? ???? ????)
            if (invoice.TaxAmount > 0)
            {
                journalEntry.Lines.Add(new JournalEntryLine
                {
                    AccountId = AccountingConstants.VatAccountId,
                    Debit = 0,
                    Credit = invoice.TaxAmount,
                    Description = "?????? ?? ???? ?????? ?????? " + invoice.InvoiceNumber
                });
            }
        }
        else // Purchase
        {
            // ??????: ???? ?? ???? ?? ?????
            journalEntry.Lines.Add(new JournalEntryLine
            {
                AccountId = AccountingConstants.PurchaseExpenseAccountId,
                Debit = invoice.TotalAmount,
                Credit = 0,
                Description = "???? ???? ?? " + invoice.CustomerName
            });

            // ??????: ?????? ???? (?? ???? ????)
            if (invoice.TaxAmount > 0)
            {
                journalEntry.Lines.Add(new JournalEntryLine
                {
                    AccountId = AccountingConstants.VatAccountId,
                    Debit = invoice.TaxAmount,
                    Credit = 0,
                    Description = "?????? ?? ???? ?????? ???? " + invoice.InvoiceNumber
                });
            }

            // ????????: ?????/???????? ?? ???? ??
            journalEntry.Lines.Add(new JournalEntryLine
            {
                AccountId = AccountingConstants.CashAndReceivablesAccountId,
                Debit = 0,
                Credit = invoice.NetAmount,
                Description = "???? ???? ?? " + invoice.CustomerName
            });
        }

        return journalEntry;
    }
}

