using DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Interfaces
{
    public interface IAccountRepository
    {
        Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1);

        Task<AccountTransactionDTO?> DepositAsync(DepositDTO deposit);

        Task<DepositAccountDTO?> GetDepositAccountAsync(int accountId);

        Task<AccountTransactionDTO?> WithdrawalAsync(WithdrawalDTO withdrawal);

        Task<WithdrawalAccountDTO?> GetWithdrawalAccountAsync(int accountId);
        Task<TransferResultDTO?> TransferAsync(TransferDTO transfer);
    }
}
