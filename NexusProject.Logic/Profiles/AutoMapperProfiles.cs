using AutoMapper;
using NexusProject.Logic.Dto;
using NexusProject.Logic.Models;

namespace NexusProject.Logic.Profiles;

public class AutoMapperProfiles : Profile
{
    public AutoMapperProfiles()
    {
        CreateMap<CurrencyNbp, CurrencyDto>();
        CreateMap<Rate, RateDto>()
          .ForMember(dest => dest.Mid, opt =>  opt.MapFrom(src => (src.Ask + src.Bid) / 2m));
    }
}
