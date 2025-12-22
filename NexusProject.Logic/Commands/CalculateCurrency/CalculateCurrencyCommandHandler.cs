using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using NexusProject.Logic.Consts;
using NexusProject.Logic.Dto;
using NexusProject.Logic.Interfaces;

namespace NexusProject.Logic.Commands.CalculateCurrency;

public class CalculateCurrencyCommandHandler : IRequestHandler<CalculateCurrencyCommand, CalculateDataDto>
{
    private readonly INbpCurrencyHttpRepository _currencyRepository;
    private readonly ICalculationService _calculationService;
    private readonly IMapper _mapper;
    private readonly ILogger<CalculateCurrencyCommandHandler> _logger;

    public CalculateCurrencyCommandHandler(INbpCurrencyHttpRepository currencyRepository, ICalculationService calculationService, IMapper mapper, ILogger<CalculateCurrencyCommandHandler> logger)
    {
        _currencyRepository = currencyRepository;
        _calculationService = calculationService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CalculateDataDto> Handle(CalculateCurrencyCommand request, CancellationToken cancellationToken)
    {
        var currencyA = !request.CurrencyACode.Equals(ConstValues.NbpPln, StringComparison.CurrentCultureIgnoreCase)
            ? _mapper.Map<CurrencyDto>(await _currencyRepository.GetCurrencyByCodeAndDateAsync(request.CurrencyACode, request.StartDate, request.EndDate, request.Url))
                : null;
        var currencyB = !request.CurrencyBCode.Equals(ConstValues.NbpPln, StringComparison.CurrentCultureIgnoreCase)
            ? _mapper.Map<CurrencyDto>(await _currencyRepository.GetCurrencyByCodeAndDateAsync(request.CurrencyBCode, request.StartDate, request.EndDate, request.Url))
              : null;
        _logger.LogInformation($"Calculating currency for  {request.CurrencyACode} and {request.CurrencyBCode}");
        return _calculationService.CalculateTable(currencyA, currencyB);
    }
}