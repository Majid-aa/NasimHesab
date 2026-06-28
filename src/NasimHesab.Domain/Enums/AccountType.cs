namespace NasimHesab.Domain.Enums;

public enum AccountType
{
    Asset = 1,      // دارایی
    Liability = 2,  // تعهدات (بدهی)
    Equity = 3,     // حقوق صاحبان سهام
    Revenue = 4,    // درآمد
    Expense = 5     // هزینه
}

public enum AccountNature
{
    Debit = 1,   // بدهکار
    Credit = 2   // بستانکار
}