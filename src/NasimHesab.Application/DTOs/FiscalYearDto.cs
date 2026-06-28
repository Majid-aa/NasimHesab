namespace NasimHesab.Application.DTOs;

public class FiscalYearDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsClosed { get; set; }
    public bool IsCurrent { get; set; }
}
