using MediatR;
using NexusProject.Logic.Dto;

namespace NexusProject.Logic.Queries.GetCurrencyByCode;

public record GetCurrencyByCodeQuery(string CurrencyCode, string Url) : IRequest<CurrencyDto>
{
}