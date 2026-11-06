using AutoMapper;
using DataAccessLayer.DTOs;
using Web.ViewModels.Home;
using Web.ViewModels.Customers;
using Web.ViewModels.Accounts;
using Web.ViewModels.StaffUsers;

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
            CreateMap<StaffUserSearchResultDTO, StaffUserSearchResultViewModel>();
            CreateMap<StaffUserSearchViewModel, StaffUserSearchResultDTO>();
            // Map StaffUserEditDTO to StaffUserEditViewModel, ignoring the SelectedRole property
            CreateMap<StaffUserEditDTO, StaffUserEditViewModel>().ForMember(destination => destination.SelectedRole, options => options.Ignore());
            CreateMap<StaffUserEditDTO, StaffUserEditViewModel>().ForMember(destination => destination.SelectedRole, options => options.Ignore()).ForMember(destination => destination.Search, options => options.Ignore());
        }
    }
}
