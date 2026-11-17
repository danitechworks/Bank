using DataAccessLayer.Context;
using DataAccessLayer.DTOs;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace DataAccessLayer.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly BankDbContext _context;
        public AccountRepository(BankDbContext context)
        {
            _context = context;
        }   

        public async Task<AccountDetailsDTO?> GetAccountByIdAsync(int id, int page = 1, bool oldestFirst = false)
        {
            page = Math.Max(1, page);

            var account = await _context.Accounts
                .AsNoTracking()
                .Where(a => a.AccountId == id)
                .Select(a => new AccountDetailsDTO
                {
                    AccountId = a.AccountId,
                    Balance = a.Balance,
                })
                .SingleOrDefaultAsync();

            if (account is null)
                return null;

            account.CustomerNames = await _context.Dispositions
                .AsNoTracking()
                .Where(d => d.AccountId == id)
                .Select(d => d.Customer.Givenname + " " + d.Customer.Surname)
                .Distinct()
                .ToListAsync();
            var transactions = _context.Transactions
                .AsNoTracking()
                .Where(t => t.AccountId == id);

            var orderedTransactions = oldestFirst
                ? transactions.OrderBy(t => t.Date).ThenBy(t => t.TransactionId)
                : transactions.OrderByDescending(t => t.Date)
                              .ThenByDescending(t => t.TransactionId);

            account.Transactions = await orderedTransactions
                .Skip((page - 1) * 20)
                .Take(21)
                .Select(t => new AccountTransactionDTO
                {
                    TransactionId = t.TransactionId,
                    Date = t.Date,
                    Type = t.Type,
                    Operation = t.Operation,
                    Amount = t.Amount,
                    Balance = t.Balance,
                        
                })                  
                    
                .ToListAsync();
                account.HasMore = account.Transactions.Count > 20;
                account.Transactions = account.Transactions.Take(20).ToList();

            return account;
        }

        public async Task<AccountTransactionDTO?> DepositAsync(DepositDTO deposit)
        {
            if (deposit.Amount <= 0)
                throw new ArgumentException("Deposit amount must be greater than zero.", nameof(deposit.Amount));

            if (decimal.Round(deposit.Amount, 2) != deposit.Amount)
            {
                throw new ArgumentException(
                    "Deposit amount must have no more than two decimal places.",
                    nameof(deposit.Amount));
            }

            var account = await _context.Accounts
                .SingleOrDefaultAsync(a => a.AccountId == deposit.AccountId);

            if (account == null)
                return null;

            if (deposit.Amount > 99999999999.99m - account.Balance)
            {
                return null;
            }

            account.Balance += deposit.Amount;
            var transaction = new Transaction
            {
                AccountId = deposit.AccountId,
                Date = DateOnly.FromDateTime(DateTime.Today),
                Type = "Credit",
                Operation = deposit.Operation,
                Amount = deposit.Amount,
                Balance = account.Balance
            };
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return new AccountTransactionDTO
            {
                TransactionId = transaction.TransactionId,
                Date = transaction.Date,
                Type = transaction.Type,
                Operation = transaction.Operation,
                Amount = transaction.Amount,
                Balance = transaction.Balance
            };
        }

        public async Task<DepositAccountDTO?> GetDepositAccountAsync(int accountId)
        {
            var account = await _context.Accounts
                .AsNoTracking()
                .Where(a => a.AccountId == accountId)
                .Select(a => new { a.AccountId, a.Balance })
                .SingleOrDefaultAsync();

            if (account is null)
            {
                return null;
            }

            var customerNames = await _context.Dispositions
                .AsNoTracking()
                .Where(d => d.AccountId == accountId)
                .Select(d => d.Customer.Givenname + " " + d.Customer.Surname)
                .Distinct()
                .ToListAsync();

            return new DepositAccountDTO
            {
                AccountId = account.AccountId,
                Balance = account.Balance,
                CustomerNames = customerNames
            };
        }

        public async Task<AccountTransactionDTO?> WithdrawalAsync(WithdrawalDTO withdrawal)
        {
            if (decimal.Round(withdrawal.Amount, 2) != withdrawal.Amount)
            {
                throw new ArgumentException(
                    "Withdrawal amount must have no more than two decimal places.",
                    nameof(withdrawal.Amount));
            }

            if (withdrawal.Amount <= 0)
                throw new ArgumentException("Withdrawal amount must be greater than zero.", nameof(withdrawal.Amount));

            var account = await _context.Accounts
                .SingleOrDefaultAsync(a => a.AccountId == withdrawal.AccountId);

            if (account == null)
                return null;

            if (withdrawal.Amount > account.Balance)
            {
                return null;
            }            

            account.Balance -= withdrawal.Amount;

            var transaction = new Transaction
            {
                AccountId = withdrawal.AccountId,
                Date = DateOnly.FromDateTime(DateTime.Today),
                Type = "Debit",
                Operation = withdrawal.Operation,
                Amount = withdrawal.Amount,
                Balance = account.Balance
            };
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return new AccountTransactionDTO
            {
                TransactionId = transaction.TransactionId,
                Date = transaction.Date,
                Type = transaction.Type,
                Operation = transaction.Operation,
                Amount = transaction.Amount,
                Balance = transaction.Balance
            };
        }

        public async Task<WithdrawalAccountDTO?> GetWithdrawalAccountAsync(int accountId)
        {
            var account = await _context.Accounts
                .AsNoTracking()
                .Where(a => a.AccountId == accountId)
                .Select(a => new { a.AccountId, a.Balance })
                .SingleOrDefaultAsync();

            if (account is null)
            {
                return null;
            }

            var customerNames = await _context.Dispositions
                .AsNoTracking()
                .Where(d => d.AccountId == accountId)
                .Select(d => d.Customer.Givenname + " " + d.Customer.Surname)
                .Distinct()
                .ToListAsync();

            return new WithdrawalAccountDTO
            {
                AccountId = account.AccountId,
                Balance = account.Balance,
                CustomerNames = customerNames
            };
        }

        public async Task<TransferResultDTO?> TransferAsync(TransferDTO transfer)
        {
            var sender = await _context.Accounts
                .SingleOrDefaultAsync(a => a.AccountId == transfer.SenderAccountId);

            var receiver = await _context.Accounts
                .SingleOrDefaultAsync(a => a.AccountId == transfer.ReceiverAccountId);

            if (sender == null || receiver == null)
            {
                return null;
            }

            if (transfer.SenderAccountId == transfer.ReceiverAccountId ||
                transfer.Amount <= 0 ||
                decimal.Round(transfer.Amount, 2) != transfer.Amount)
            {
                return null;
            }

            if (transfer.Amount > sender.Balance)
            {
                return null;
            }

            if (transfer.Amount > 99999999999.99m - receiver.Balance)
            {
                return null;
            }

            sender.Balance -= transfer.Amount;
            receiver.Balance += transfer.Amount;

            var date = DateOnly.FromDateTime(DateTime.Today);

            var senderTransaction = new Transaction
            {
                AccountId = sender.AccountId,
                Date = date,
                Type = "Debit",
                Operation = "Internal Transfer",
                Amount = transfer.Amount,
                Balance = sender.Balance
            };

            var receiverTransaction = new Transaction
            {
                AccountId = receiver.AccountId,
                Date = date,
                Type = "Credit",
                Operation = "Internal Transfer",
                Amount = transfer.Amount,
                Balance = receiver.Balance
            };

            _context.Transactions.AddRange(
                senderTransaction,
                receiverTransaction);

            await _context.SaveChangesAsync();

            return new TransferResultDTO
            {
                SenderTransaction = new AccountTransactionDTO
                {
                    TransactionId = senderTransaction.TransactionId,
                    Date = senderTransaction.Date,
                    Type = senderTransaction.Type,
                    Operation = senderTransaction.Operation,
                    Amount = senderTransaction.Amount,
                    Balance = senderTransaction.Balance
                },
                ReceiverTransaction = new AccountTransactionDTO
                {
                    TransactionId = receiverTransaction.TransactionId,
                    Date = receiverTransaction.Date,
                    Type = receiverTransaction.Type,
                    Operation = receiverTransaction.Operation,
                    Amount = receiverTransaction.Amount,
                    Balance = receiverTransaction.Balance
                }
            };
        }

        public async Task<int> GetLatestTransactionIdAsync()
        {
            var latestId = await _context.Transactions
                .MaxAsync(transaction => (int?)transaction.TransactionId);

            return latestId ?? 0;
        }

        // IasyncEnumerable reads each row using await foreach keeps each customers rows together, for 3 day rule
        public IAsyncEnumerable<TransactionScanRow> StreamTransactionScanRows(int lastProcessedId,
            int latestTransactionId,
            DateOnly windowStart,
            DateOnly today)
        {
            var query =
                from disposition in _context.Dispositions
                from transaction in disposition.Account.Transactions
                where transaction.TransactionId <= latestTransactionId
                  && ((transaction.Date >= windowStart && transaction.Date <= today)
                      || (transaction.TransactionId > lastProcessedId
                          && (transaction.Amount > 15_000m || transaction.Amount < -15_000m)))
                orderby disposition.Customer.Country,
                        disposition.CustomerId,
                        transaction.Date,
                        transaction.TransactionId
                select new TransactionScanRow(
                    disposition.Customer.Country,
                    disposition.CustomerId,
                    disposition.Customer.Givenname + " " + disposition.Customer.Surname,
                    transaction.AccountId,
                    transaction.TransactionId,
                    transaction.Date,
                    transaction.Amount);

            return query.AsAsyncEnumerable();
        }
    }
}
