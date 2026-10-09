using AutoMapper;
using DataAccessLayer.DTOs;
using Web.ViewModels.Home;

namespace Web.Mapping
{
    public class WebMappingProfile : Profile
    {
        public WebMappingProfile()
        {
            CreateMap<CountryStatsDTO, CountryStatsViewModel>();
        }
    }
}
