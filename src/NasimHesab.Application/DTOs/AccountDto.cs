using NasimHesab.Domain.Enums;

namespace NasimHesab.Application.DTOs;

public class AccountDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public AccountNature Nature { get; set; }
    public bool IsDetailAccount { get; set; }
    public bool IsActive { get; set; }
    public Guid? ParentAccountId { get; set; }
}