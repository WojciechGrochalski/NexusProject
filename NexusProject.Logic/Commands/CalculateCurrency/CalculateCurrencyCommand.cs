using MediatR;
using NexusProject.Logic.Dto;

namespace NexusProject.Logic.Commands.CalculateCurrency;

public record CalculateCurrencyCommand(string CurrencyACode, string CurrencyBCode, DateOnly? StartDate, DateOnly? EndDate, string Url) : IRequest<CalculateDataDto> { }
