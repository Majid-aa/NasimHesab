using NasimHesab.Domain.Common;

namespace NasimHesab.Domain.Entities.Commercial;

public enum InvoiceType
{
    Sale = 1,      // فروش
    Purchase = 2   // خرید
}

public enum InvoiceStatus
{
    Draft = 1,        // پیش‌نویس
    Confirmed = 2,    // تأیید شده
    Cancelled = 3     // لغو شده
}

public class Invoice : BaseEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public InvoiceType Type { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;
    
    public Guid? CustomerId { get; set; }  // برای فروش
    public Guid? SupplierId { get; set; }  // برای خرید
    
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    
    public decimal TotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal NetAmount { get; set; }
    
    public string Description { get; set; } = string.Empty;
    
    public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
}

public class InvoiceItem : BaseEntity
{
    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
    
    public string ItemName { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
    
    public string Unit { get; set; } = "عدد";
    public string? Description { get; set; }
}
