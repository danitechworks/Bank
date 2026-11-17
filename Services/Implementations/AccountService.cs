using DataAccessLayer.DTOs;
using Services.Interfaces;
using DataAccessLayer.Interfaces;

namespace Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1, bool oldestFirst = false)
        {
            return _accountRepository.GetAccountByIdAsync(id, page, oldestFirst);
        }

        public Task<AccountTransactionDTO?> DepositAsync(int accountId, decimal amount, string operation)
        {
            var deposit = new DepositDTO
            {
                AccountId = accountId,
                Amount = amount,
                Operation = operation
            };

            return _accountRepository.DepositAsync(deposit);
        }

        public Task<DepositAccountDTO?> GetDepositAccountAsync(int accountId)
        {
            return _accountRepository.GetDepositAccountAsync(accountId);
        }

        public Task<AccountTransactionDTO?> WithdrawalAsync(int accountId, decimal amount, string operation)
        {
            var withdrawal = new WithdrawalDTO
            {
                AccountId = accountId,
                Amount = amount,
                Operation = operation
            };

            return _accountRepository.WithdrawalAsync(withdrawal);
        }

        public Task<WithdrawalAccountDTO?> GetWithdrawalAccountAsync(int accountId)
        {
            return _accountRepository.GetWithdrawalAccountAsync(accountId);
        }

        public Task<TransferResultDTO?> TransferAsync(int senderAccountId, int receiverAccountId, decimal amount)
        {
            var transfer = new TransferDTO
            {
                SenderAccountId = senderAccountId,
                ReceiverAccountId = receiverAccountId,
                Amount = amount
            };

            return _accountRepository.TransferAsync(transfer);
        }
    }
}
