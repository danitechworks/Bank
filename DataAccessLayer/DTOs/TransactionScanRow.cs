namespace DataAccessLayer.DTOs;

// record compares rows by value, so we can use it to compare rows in a list
public record TransactionScanRow(
    string Country,
    int CustomerId,
    string CustomerName,
    int AccountId,
    int TransactionId,
    DateOnly Date,
    decimal Amount);