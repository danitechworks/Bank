using DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Interfaces
{
    public interface IAccountRepository
    {
        Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1);

        Task<bool> DepositAsync(DepositDTO deposit);

        Task<DepositAccountDTO?> GetDepositAccountAsync(int accountId);
    }
}
