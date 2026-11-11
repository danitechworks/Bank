namespace Services.Reporting;

public record ScanReportResult(
    int FlaggedTransactions,
    int ReportRows,
    IReadOnlyDictionary<string, string> ReportFiles);
