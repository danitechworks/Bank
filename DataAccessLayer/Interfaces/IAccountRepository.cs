using DataAccessLayer.DTOs;

namespace DataAccessLayer.Interfaces
{
    public interface IAccountRepository
    {
        Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1, bool oldestFirst = false);
        Task<AccountTransactionDTO?> DepositAsync(DepositDTO deposit);
        Task<DepositAccountDTO?> GetDepositAccountAsync(int accountId);
        Task<AccountTransactionDTO?> WithdrawalAsync(WithdrawalDTO withdrawal);
        Task<WithdrawalAccountDTO?> GetWithdrawalAccountAsync(int accountId);
        Task<TransferResultDTO?> TransferAsync(TransferDTO transfer);

        //IasyncEnumerable reads each row using await foreach keeps each customers rows together, for 3 day rule
        IAsyncEnumerable<TransactionScanRow> StreamTransactionScanRows(
            int lastProcessedId,
            int latestTransactionId,
            DateOnly windowStart,
            DateOnly today);
        Task<int> GetLatestTransactionIdAsync();
    }
}
