using AutoMapper;
using MediatR;
using Microsoft.Extensions.Options;
using NexusProject.Logic.Dto;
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
        return Task.FromResult(_mapper.Map<ConfigurationDto>(_options));
    }
}
