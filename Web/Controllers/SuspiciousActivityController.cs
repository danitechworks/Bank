using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Reporting;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;
using System.Text.Json;

namespace Web.Controllers;

[Authorize(Roles = "Admin")]
public class SuspiciousActivityController : Controller
{
    private readonly SuspiciousActivityScanRunner _runner;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public SuspiciousActivityController(
        SuspiciousActivityScanRunner runner,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _runner = runner;
        _configuration = configuration;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult ScanAndReports()
    {
        return View(GetReportFiles());
    }

    private Dictionary<string, string>? GetReportFiles()
    {
        return TempData.Peek("ScanReportFiles") is string json
            ? JsonSerializer.Deserialize<Dictionary<string, string>>(json)
            : null;
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Download(string? fileName)
    {
        var reportsFolder = GetReportsFolder();
        var reportFiles = GetReportFiles();

        if (string.IsNullOrWhiteSpace(fileName) ||
            string.IsNullOrWhiteSpace(reportsFolder) ||
            reportFiles is null ||
            !reportFiles.Values.Contains(fileName, StringComparer.Ordinal))
        {
            return NotFound();
        }

        var reportPath = Path.GetFullPath(Path.Combine(reportsFolder, fileName));

        return System.IO.File.Exists(reportPath)
            ? PhysicalFile(reportPath, "text/plain", fileName)
            : NotFound();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Run()
    {
        var reportsFolder = GetReportsFolder();

        if (string.IsNullOrWhiteSpace(reportsFolder) && _environment.IsDevelopment())
        {
            reportsFolder = GetReportsFolder();
        }

        if (string.IsNullOrWhiteSpace(reportsFolder))
        {
            TempData["Error"] = "Set a reports folder before running the suspicious activity scan.";
            return RedirectToAction(nameof(ScanAndReports));
        }

        var connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        var results = await _runner.RunAsync(reportsFolder, connectionString);

        TempData["ScanSuccess"] = $"Scan complete. Flagged transactions: {results.FlaggedTransactions:N0}. Report rows: {results.ReportRows:N0}.";

        TempData["ScanReportFiles"] = JsonSerializer.Serialize(results.ReportFiles);
        return RedirectToAction(nameof(ScanAndReports));
    }

    private string? GetReportsFolder()
    {
        var reportsFolder = _configuration["SuspiciousActivity:ReportsPath"];

        if (string.IsNullOrWhiteSpace(reportsFolder) && _environment.IsDevelopment())
        {
            return Path.GetFullPath(Path.Combine(
                _environment.ContentRootPath, "..", "SuspiciousActivity.Scanner", "Reports"));
        }

        return reportsFolder;
    }
}
