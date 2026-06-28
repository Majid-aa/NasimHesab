using MediatR;
using NasimHesab.Domain.Entities.Financial;
using NasimHesab.Domain.Interfaces;

namespace NasimHesab.Application.Features.FiscalYears.Commands.CreateFiscalYear;

public class CreateFiscalYearCommandHandler : IRequestHandler<CreateFiscalYearCommand, Guid>
{
    private readonly IFiscalYearRepository _fiscalYearRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFiscalYearCommandHandler(IFiscalYearRepository fiscalYearRepository, IUnitOfWork unitOfWork)
    {
        _fiscalYearRepository = fiscalYearRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateFiscalYearCommand request, CancellationToken cancellationToken)
    {
        if (request.IsCurrent)
        {
            // اگر این سال مالی جدید "جاری" است، بقیه را غیرجاری کن
            var allYears = await _fiscalYearRepository.GetAllAsync();
            foreach (var year in allYears.Where(y => y.IsCurrent))
            {
                year.IsCurrent = false;
                _fiscalYearRepository.Update(year);
            }
        }

        var fiscalYear = new FiscalYear
        {
            Title = request.Title,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsCurrent = request.IsCurrent,
            IsClosed = false
        };

        await _fiscalYearRepository.AddAsync(fiscalYear);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return fiscalYear.Id;
    }
}
