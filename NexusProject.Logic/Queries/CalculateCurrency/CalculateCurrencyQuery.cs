using MediatR;
using NexusProject.Logic.Dto;

namespace NexusProject.Logic.Queries.CalculateCurrency;

public record CalculateCurrencyQuery(string CurrencyACode, string CurrencyBCode, DateOnly StartDate, DateOnly EndDate) : IRequest<CalculateDataDto> { }
