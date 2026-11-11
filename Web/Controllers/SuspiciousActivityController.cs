using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Reporting;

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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Run()
    {
        var reportsFolder = _configuration["SuspiciousActivity:ReportsPath"];

        if (string.IsNullOrWhiteSpace(reportsFolder) && _environment.IsDevelopment())
        {
            reportsFolder = Path.GetFullPath(Path.Combine(
                _environment.ContentRootPath, "..", "SuspiciousActivity.Scanner", "Reports"));
        }

        if (string.IsNullOrWhiteSpace(reportsFolder))
        {
            TempData["Error"] = "Set a reports folder before running the suspicious activity scan.";
            return RedirectToAction("Index", "Home");
        }

        var connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        var flaggedRows = await _runner.RunAsync(reportsFolder, connectionString);

        TempData["Success"] = $"Scan complete. Wrote {flaggedRows:N0} customer transaction rows.";
        return RedirectToAction("Index", "Home");
    }
}
