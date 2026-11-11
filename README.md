# Nordhaven Bank

Nordhaven Bank is an ASP.NET Core banking operations simulator. It brings customer and account administration, staff access, and suspicious transaction reporting into one application. I built it as an individual Advanced C# project at YH Akademin and deployed the web app to Azure App Service with Azure SQL Database.

[Open the live dashboard](https://bankapp-dani-school-btaqeaege7cufjcq.swedencentral-01.azurewebsites.net/)

Educational project. No real banking services.

## What you can do

- **Public dashboard** — Explore customer counts, account counts, and balances by country. Each country’s public Top 10 page uses a 60-second response cache keyed by country.
- **Customer and account operations** — Search by customer number, name, or city, review account balances and transaction history, and create or update customer records. A new customer receives a linked account with a zero balance.
- **Transactions** — Record deposits, withdrawals, and transfers in SEK. The interface shows the details before confirmation and provides a receipt after completion.
- **Staff administration** — Administrators can create, find, update, and delete staff accounts and assign the Administrator or Cashier role. Configured administrator accounts have additional protections.
- **Suspicious activity reporting** — Run an incremental scan from Visual Studio or the administrator’s **Scan and Reports** page. The web page provides a summary and private downloads for the four country reports.

Staff operations require an authorized account.

## Architecture

| Project | Responsibility |
| --- | --- |
| [Web](Web/) | ASP.NET Core MVC and Razor views, ASP.NET Core Identity, form validation, and AutoMapper mappings into view models. |
| [Services](Services/) | Business rules and application workflows, including the shared suspicious activity scan and report writer. |
| [DataAccessLayer](DataAccessLayer/) | EF Core repositories, SQL Server persistence, and migrations. |
| [SuspiciousActivity.Scanner](SuspiciousActivity.Scanner/) | Standalone .NET console app that runs the shared scan against the Bank database. |

The web controllers call services, and the services use repositories for database access. Razor views receive view models or purpose-built result data. The console and web entry points share the scan rules, checkpoint handling, and report generation.

## Run locally

You’ll need the **.NET 10 SDK**, **Visual Studio with .NET 10 and ASP.NET support**, **SQL Server**, and the **Bank database backup supplied with the assignment**.

1. Restore the supplied Bank database to your SQL Server instance. The backup provides the base banking tables and sample data. Web applies the application’s EF Core migrations at startup.
2. Check `ConnectionStrings:DefaultConnection` in [Web/appsettings.json](Web/appsettings.json). Use the checked-in setting if it matches your SQL Server instance and restored database name. Otherwise, update it locally.
3. Open [Bank.slnx](Bank.slnx), choose **Web** as the startup project, select the **https** launch profile, and press **F5**.
4. Use a provisioned Administrator or Cashier account to try the staff workflows. Contact the maintainer privately if you need demo access.

For local Visual Studio runs, the standalone scanner reads the same `DefaultConnection` from `Web/appsettings.json`. It also accepts a `ConnectionStrings__DefaultConnection` environment variable.

## Run the suspicious activity scanner

Select **SuspiciousActivity.Scanner** as the startup project and press **F5**, or sign in as an Administrator in the web app and choose **Suspicious Activity → Scan and Reports → Run Scan**.

- An individual transaction is flagged when its absolute amount exceeds **15,000 SEK**.
- The cumulative rule checks whether a customer’s total transaction volume across linked accounts exceeds **23,000 SEK** over today and the previous two calendar days. The source transaction dates have day-level precision.
- The scan saves a timestamped `.txt` report for each of Denmark, Finland, Norway, and Sweden. A shared account can produce multiple customer report rows for one flagged transaction, so the summary shows both counts.
- A database-specific checkpoint records the last transaction ID covered by a successful run. Earlier transactions within the three-day window still contribute to the total. Reports include newly processed flagged transactions.

Local runs save the files under `SuspiciousActivity.Scanner/Reports` and print the folder in the console. On Azure, the web app uses its `SuspiciousActivity__ReportsPath` App Service setting for private, persistent report storage. Administrators can download the results from the scan page.

## Author

Designed and developed by **Dannell Bayer**. [Portfolio](https://dannellbayer.com) · [LinkedIn](https://www.linkedin.com/in/dannell-bayer/)
