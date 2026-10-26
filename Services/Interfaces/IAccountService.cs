using DataAccessLayer.DTOs;

namespace Services.Interfaces
{
    public interface IAccountService
    {
        Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1);

        Task<AccountTransactionDTO?> DepositAsync(DepositDTO deposit);

        Task<DepositAccountDTO?> GetDepositAccountAsync(int accountId);
    }
}
