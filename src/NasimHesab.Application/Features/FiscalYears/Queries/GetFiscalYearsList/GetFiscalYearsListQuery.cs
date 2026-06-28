using MediatR;
using NasimHesab.Application.DTOs;

namespace NasimHesab.Application.Features.FiscalYears.Queries.GetFiscalYearsList;

public class GetFiscalYearsListQuery : IRequest<IReadOnlyList<FiscalYearDto>>
{
}
