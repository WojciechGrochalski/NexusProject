using MediatR;
using NexusProject.Logic.Dto;

namespace NexusProject.Logic.Queries.GetCurrencyByCode;

public record GetCurrencyByCodeQuery : IRequest<CurrencyDto>
{
    public string CurrencyCode { get; set; }

    public GetCurrencyByCodeQuery(string currencyCode)
    {
        CurrencyCode = currencyCode;
    }
}