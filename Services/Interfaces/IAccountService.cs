using DataAccessLayer.DTOs;

namespace Services.Interfaces
{
    public interface IAccountService
    {
        Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1);
    }
}
