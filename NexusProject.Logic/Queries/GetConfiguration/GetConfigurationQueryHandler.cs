using AutoMapper;
using MediatR;
using Microsoft.Extensions.Options;
using NexusProject.Logic.Dto;
using NexusProject.Logic.Enums;
using NexusProject.Logic.Models;
using NexusProject.Logic.Options;

namespace NexusProject.Logic.Queries.GetConfiguration;

public class GetConfigurationQueryHandler : IRequestHandler<GetConfigurationQuery, ConfigurationDto>
{
    private readonly ServiceOptions _options;
    private readonly IMapper _mapper;

    public GetConfigurationQueryHandler(IOptions<ServiceOptions> options, IMapper mapper)
    {
        _options = options.Value;
        _mapper = mapper;
    }

    public Task<ConfigurationDto> Handle(GetConfigurationQuery request, CancellationToken cancellationToken)
    {
        var configuration = _mapper.Map<ConfigurationDto>(_options);
        configuration.Apis = ProcessCurrencySortOrder(_options.CurrencySortOrder, configuration.Apis);
        return Task.FromResult(configuration);
    }

    private static IEnumerable<ApiModel> ProcessCurrencySortOrder(CurrencySortOrder currencySortOrder, IEnumerable<ApiModel> apis)
    {
        switch (currencySortOrder)
        {
            case CurrencySortOrder.ByCodeAsc:
                foreach (ApiModel api in apis)
                {
                    api.SupportedCurrencies = api.SupportedCurrencies.OrderBy(c => c.Code);
                }
                return apis;

            case CurrencySortOrder.ByCodeDesc:
                foreach (ApiModel api in apis)
                {
                    api.SupportedCurrencies = api.SupportedCurrencies.OrderByDescending(c => c.Code);
                }
                return apis;

            case CurrencySortOrder.ByNameAsc:
                foreach (ApiModel api in apis)
                {
                    api.SupportedCurrencies = api.SupportedCurrencies.OrderBy(c => c.Currency);
                }
                return apis;

            case CurrencySortOrder.ByNameDesc:
                foreach (ApiModel api in apis)
                {
                    api.SupportedCurrencies = api.SupportedCurrencies.OrderByDescending(c => c.Currency);
                }
                return apis;

            default:
                foreach (ApiModel api in apis)
                {
                    api.SupportedCurrencies = api.SupportedCurrencies.OrderBy(c => c.Code);
                }
                return apis;
        }
    }
}
