using AutoMapper;
using DataAccessLayer.DTOs;
using Web.ViewModels.Home;
using Web.ViewModels.Customers;

namespace Web.Mapping
{
    public class WebMappingProfile : Profile
    {
        public WebMappingProfile()
        {
            CreateMap<CountryStatsDTO, CountryStatsViewModel>();
            CreateMap<TopCustomerDTO, TopCustomerViewModel>();
            CreateMap<CustomerDetailsDTO, CustomerByIdViewModel>(); 
            CreateMap<CustomerAccountDTO, CustomerAccountViewModel>();
            CreateMap<CustomerSearchResultDTO, CustomerSearchResultViewModel>();
        }
    }
}
