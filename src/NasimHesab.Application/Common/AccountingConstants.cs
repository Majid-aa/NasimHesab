namespace NasimHesab.Application.Common;

public static class AccountingConstants
{
    // کدهای حساب ثابت برای سند خودکار فاکتور
    public static readonly Guid CashAndReceivablesAccountId = Guid.Parse("A8F3FF09-2726-4C42-ADD3-6DA73D8B8EB1"); // 11
    public static readonly Guid VatAccountId = Guid.Parse("E6793AD2-A153-4EED-AC81-FDC5DF866A1B");                  // 21
    public static readonly Guid SalesRevenueAccountId = Guid.Parse("84207287-20D8-48A5-9E7F-6399F12529FD");        // 41
    public static readonly Guid PurchaseExpenseAccountId = Guid.Parse("0CDDA86F-951A-4C01-A158-B30B04C15240");     // 51
}
