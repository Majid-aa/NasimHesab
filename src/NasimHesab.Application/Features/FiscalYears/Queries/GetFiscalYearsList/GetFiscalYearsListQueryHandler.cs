using MediatR;
using NasimHesab.Application.DTOs;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.FiscalYears.Queries.GetFiscalYearsList;

public class GetFiscalYearsListQueryHandler : IRequestHandler<GetFiscalYearsListQuery, IReadOnlyList<FiscalYearDto>>
{
    private readonly IFiscalYearRepository _fiscalYearRepository;

    public GetFiscalYearsListQueryHandler(IFiscalYearRepository fiscalYearRepository)
    {
        _fiscalYearRepository = fiscalYearRepository;
    }

    public async Task<IReadOnlyList<FiscalYearDto>> Handle(GetFiscalYearsListQuery request, CancellationToken cancellationToken)
    {
        var years = await _fiscalYearRepository.GetAllAsync();

        return years.Select(y => new FiscalYearDto
        {
            Id = y.Id,
            Title = y.Title,
            StartDate = y.StartDate,
            EndDate = y.EndDate,
            IsClosed = y.IsClosed,
            IsCurrent = y.IsCurrent
        }).OrderByDescending(y => y.StartDate).ToList();
    }
}
