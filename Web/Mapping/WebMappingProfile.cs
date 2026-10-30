using AutoMapper;
using DataAccessLayer.DTOs;
using Web.ViewModels.Home;
using Web.ViewModels.Customers;
using Web.ViewModels.Accounts;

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
            CreateMap<AccountDetailsDTO, AccountDetailsViewModel>();
            CreateMap<AccountTransactionDTO, AccountTransactionViewModel>();
            CreateMap<DepositViewModel, DepositDTO>();
            CreateMap<WithdrawalViewModel, WithdrawalDTO>();
            CreateMap<TransferViewModel, TransferDTO>();
        }
    }
}
