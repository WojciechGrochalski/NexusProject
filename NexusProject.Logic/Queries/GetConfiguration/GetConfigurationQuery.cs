using MediatR;
using NexusProject.Logic.Dto;

namespace NexusProject.Logic.Queries.GetConfiguration;

public record GetConfigurationQuery() : IRequest<ConfigurationDto> { }