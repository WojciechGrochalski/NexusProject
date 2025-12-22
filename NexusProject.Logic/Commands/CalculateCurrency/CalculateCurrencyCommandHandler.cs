using AutoMapper;
using MediatR;
using NexusProject.Logic.Consts;
using NexusProject.Logic.Dto;
using NexusProject.Logic.Interfaces;

namespace NexusProject.Logic.Commands.CalculateCurrency;

public class CalculateCurrencyCommandHandler : IRequestHandler<CalculateCurrencyCommand, CalculateDataDto>
{
    private readonly INbpCurrencyRepository _currencyRepository;
    private readonly ICalculationService _calculationService;
    private readonly IMapper _mapper;

    public CalculateCurrencyCommandHandler(INbpCurrencyRepository currencyRepository, ICalculationService calculationService, IMapper mapper)
    {
        _currencyRepository = currencyRepository;
        _calculationService = calculationService;
        _mapper = mapper;
    }

    public async Task<CalculateDataDto> Handle(CalculateCurrencyCommand request, CancellationToken cancellationToken)
    {
        var currencyA = !request.CurrencyACode.Equals(ConstValues.NbpPln, StringComparison.CurrentCultureIgnoreCase)
            ? _mapper.Map<CurrencyDto>(await _currencyRepository.GetCurrencyByCodeAndDateAsync(request.CurrencyACode, request.StartDate, request.EndDate, request.Url))
                : null;
        var currencyB = !request.CurrencyBCode.Equals(ConstValues.NbpPln, StringComparison.CurrentCultureIgnoreCase)
            ? _mapper.Map<CurrencyDto>(await _currencyRepository.GetCurrencyByCodeAndDateAsync(request.CurrencyBCode, request.StartDate, request.EndDate, request.Url))
              : null;

        return _calculationService.CalculateTable(currencyA, currencyB);
    }
}