using AutoMapper;
using MediatR;
using NexusProject.Logic.Dto;
using NexusProject.Logic.Interfaces;

namespace NexusProject.Logic.Queries.GetCurrencyByCode;

public class GetCurrencyByCodeQueryHandler : IRequestHandler<GetCurrencyByCodeQuery, CurrencyDto>
{
    private readonly INbpCurrencyRepository _currencyRepository;
    private readonly IMapper _mapper;

    public GetCurrencyByCodeQueryHandler(INbpCurrencyRepository currencyRepository, IMapper mapper)
    {
        _currencyRepository = currencyRepository;
        _mapper = mapper;
    }

    public async Task<CurrencyDto> Handle(GetCurrencyByCodeQuery request, CancellationToken cancellationToken)
    {
        return _mapper.Map<CurrencyDto>(await _currencyRepository.GetCurrencyByCodeAsync(request.CurrencyCode, request.Url));
    }
}