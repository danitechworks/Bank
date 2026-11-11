using DataAccessLayer.DTOs;
using DataAccessLayer.Interfaces;

namespace Services.Implementations;

public class SuspiciousActivityService
{
    private readonly IAccountRepository _accountRepository;

    public SuspiciousActivityService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public Task<int> GetLatestTransactionIdAsync()
    {
        return _accountRepository.GetLatestTransactionIdAsync();
    }

    public async IAsyncEnumerable<TransactionScanRow> FindSuspiciousTransactionsAsync(int lastProcessedId = 0, int latestTransactionId = int.MaxValue)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var windowStart = today.AddDays(-2);

        int? currentCustomerId = null;
        var recentRows = new List<TransactionScanRow>();

        await foreach (var row in _accountRepository.StreamTransactionScanRows(lastProcessedId, latestTransactionId, windowStart, today))
        {
            if (row.CustomerId != currentCustomerId)
            {
                foreach (var suspiciousRow in GetSuspiciousRecentRows(recentRows))
                {
                    // yield return returns each suspicious row to the caller, allowing them to process it immediately without waiting for the entire list to be built
                    if (suspiciousRow.TransactionId > lastProcessedId)
                    {
                        yield return suspiciousRow;
                    }
                }

                recentRows.Clear();
                currentCustomerId = row.CustomerId;
            }

            if (row.Date >= windowStart && row.Date <= today)
            {
                recentRows.Add(row);
            }
            else if (Math.Abs(row.Amount) > 15_000m)
            {
                yield return row;
            }
        }

        foreach (var suspiciousRow in GetSuspiciousRecentRows(recentRows))
        {
            yield return suspiciousRow;
        }
    }

    private static IEnumerable<TransactionScanRow> GetSuspiciousRecentRows(
        List<TransactionScanRow> recentRows)
    {
        var total = recentRows.Sum(row => Math.Abs(row.Amount));

        return recentRows.Where(row => total > 23_000m || Math.Abs(row.Amount) > 15_000m);
    }
}