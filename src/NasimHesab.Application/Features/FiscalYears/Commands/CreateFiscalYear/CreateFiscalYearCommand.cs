using MediatR;

namespace NasimHesab.Application.Features.FiscalYears.Commands.CreateFiscalYear;

public class CreateFiscalYearCommand : IRequest<Guid>
{
    public string Title { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
}
