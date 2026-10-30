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

        public Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1)
        {
            return _accountRepository.GetAccountByIdAsync(id, page);
        }

        public Task<AccountTransactionDTO?> DepositAsync(DepositDTO deposit)
        {
            return _accountRepository.DepositAsync(deposit);
        }

        public Task<DepositAccountDTO?> GetDepositAccountAsync(int accountId)
        {
            return _accountRepository.GetDepositAccountAsync(accountId);
        }

        public Task<AccountTransactionDTO?> WithdrawalAsync(WithdrawalDTO withdrawal)
        {
            return _accountRepository.WithdrawalAsync(withdrawal);
        }

        public Task<WithdrawalAccountDTO?> GetWithdrawalAccountAsync(int accountId)
        {
            return _accountRepository.GetWithdrawalAccountAsync(accountId);
        }

        public Task<TransferResultDTO?> TransferAsync(TransferDTO transfer)
        {
            return _accountRepository.TransferAsync(transfer);
        }
    }
}
