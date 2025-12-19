using AutoMapper;
using MediatR;
using NexusProject.Logic.Dto;
using NexusProject.Logic.Interfaces;

namespace NexusProject.Logic.Queries.CalculateCurrency;

public class CalculateCurrencyQueryHandler : IRequestHandler<CalculateCurrencyQuery, CalculateDataDto>
{
    private readonly ICurrencyRepository _currencyRepository;
    private readonly ICalculationService _calculationService;
    private readonly IMapper _mapper;

    public CalculateCurrencyQueryHandler(ICurrencyRepository currencyRepository, ICalculationService calculationService, IMapper mapper)
    {
        _currencyRepository = currencyRepository;
        _calculationService = calculationService;
        _mapper = mapper;
    }

    public async Task<CalculateDataDto> Handle(CalculateCurrencyQuery request, CancellationToken cancellationToken)
    {

        var currencyA = !request.CurrencyACode.Equals("pln", StringComparison.CurrentCultureIgnoreCase)
            ? _mapper.Map<CurrencyDto>(await _currencyRepository.GetCurrencyByCodeAndDateAsync(request.CurrencyACode, request.StartDate, request.EndDate))
                : null;
        var currencyB = !request.CurrencyBCode.Equals("pln", StringComparison.CurrentCultureIgnoreCase)
            ? _mapper.Map<CurrencyDto>(await _currencyRepository.GetCurrencyByCodeAndDateAsync(request.CurrencyBCode, request.StartDate, request.EndDate))
              : null;

        return _calculationService.CalculateTable(currencyA, currencyB);
    }
}