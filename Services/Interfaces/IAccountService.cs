using DataAccessLayer.DTOs;

namespace Services.Interfaces
{
    public interface IAccountService
    {
        Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1, bool oldestFirst = false);

        Task<AccountTransactionDTO?> DepositAsync(int accountId, decimal amount, string operation);

        Task<DepositAccountDTO?> GetDepositAccountAsync(int accountId);

        Task<AccountTransactionDTO?> WithdrawalAsync(int accountId, decimal amount, string operation);

        Task<WithdrawalAccountDTO?> GetWithdrawalAccountAsync(int accountId);

        Task<TransferResultDTO?> TransferAsync(int senderAccountId, int receiverAccountId, decimal amount);
    }
}
