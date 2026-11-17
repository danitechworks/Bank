# Nordhaven Bank

**A full-stack banking administration system built with ASP.NET Core MVC, Entity Framework Core, and SQL Server.**

Nordhaven Bank is a banking operations simulator designed for managing customers, accounts, financial transactions, and staff administration. The application includes role-based authorization, interactive analytics, transaction validation, and automated suspicious-activity detection.

Developed as an individual Advanced C# project at YH Akademin, Nordhaven Bank demonstrates layered application architecture, database-first development, secure financial workflows, and cloud deployment.

The application is hosted on **Microsoft Azure App Service**, with **Azure SQL Database**.

**[View Live Application](https://bankapp-dani-school-btaqeaege7cufjcq.swedencentral-01.azurewebsites.net/)**

*Educational project using simulated banking data. No real banking services are provided.*

---

## Features

### Dashboard & Analytics

- Public dashboard displaying customer counts, account counts, and total account balances across Denmark, Finland, Norway, and Sweden.
- Interactive country statistics with access to each country's 10 highest-balance customers.
- ASP.NET Core Response Caching with a 60-second duration, varying by country.

### Customer & Account Management

- Search customers by name, city, or customer number.
- View detailed customer profiles, associated accounts, and combined balances.
- Create customers with automatically generated customer numbers and linked zero-balance accounts.
- Update existing customer information with client-side and server-side validation.
- View account balances and transaction histories with AJAX-based pagination.

### Financial Transactions

- Process deposits, withdrawals, and transfers between accounts.
- Validate transaction amounts and prevent overdrafts.
- Use database transactions to ensure related financial operations succeed or fail together.
- Present confirmation modals before executing transactions.
- Generate detailed transaction receipts containing account information, transaction IDs, amounts, and updated balances.
- Provide contextual navigation for viewing transaction histories or initiating additional operations.

### Authentication & Staff Administration

- ASP.NET Core Identity authentication with Administrator and Cashier roles.
- Role-based authorization protecting administrative functions.
- Administrator functionality for creating, viewing, updating, and deleting staff accounts.
- Role assignment and management.
- Protected administrator accounts that cannot be modified or deleted.
- Separate staff permissions for user administration and banking operations.

### Suspicious Activity Detection

Nordhaven Bank includes a standalone .NET console application and an administrative web interface for detecting and reporting potentially suspicious transactions.

The scanner applies these rules and generates reports.

- Flags individual transactions exceeding **15,000 SEK** in absolute value.
- Identifies customers whose total transaction volume exceeds **23,000 SEK** across the current and previous two calendar days.
- Processes transaction data across Denmark, Finland, Norway, and Sweden.
- Generates timestamped text reports identifying affected customers, accounts, and transactions.
- Tracks previously processed transactions using database-specific checkpoints.
- Processes only newly encountered suspicious transactions while considering earlier transactions within the relevant detection window.
- Shares business logic, database access, and reporting functionality between the console application and web interface.

Administrators can initiate scans, review results, and download reports directly from the application.

---

## Technology Stack

| Category | Technologies |
| --- | --- |
| Backend | C#, .NET 10, ASP.NET Core MVC |
| Frontend | Razor Views, Bootstrap, JavaScript, AJAX |
| Database | SQL Server, Entity Framework Core, LINQ |
| Architecture | Layered Architecture, Services, Repository Pattern, DTOs, ViewModels |
| Object Mapping | AutoMapper |
| Authentication | ASP.NET Core Identity, Role-Based Authorization |
| Validation | Client-Side and Server-Side Validation |
| Cloud Hosting | Azure App Service, Azure SQL Database |
| Additional Application | .NET Console Application |

---

## Solution Architecture

The solution follows a layered architecture that separates presentation, business logic, and data access.

| Project | Responsibility |
| --- | --- |
| [Web](Web/) | ASP.NET Core MVC application, Razor views, Identity, controllers, validation, and ViewModel mapping |
| [Services](Services/) | Business rules, financial operations, application workflows, and suspicious-activity detection |
| [DataAccessLayer](DataAccessLayer/) | EF Core repositories, database persistence, and migrations |
| [SuspiciousActivity.Scanner](SuspiciousActivity.Scanner/) | Standalone console application for running transaction scans and generating reports |

### Design Principles

**Separation of Concerns**

Controllers handle incoming requests and delegate business operations to services. Services interact with the database through repositories, keeping persistence logic separate from the presentation layer.

**Database First**

The application uses an existing SQL Server banking database. Entity Framework Core provides database access through the generated entities and DbContext.

**DTOs, ViewModels & AutoMapper**

Data Transfer Objects and ViewModels separate database entities from the application's presentation layer. AutoMapper simplifies mapping between application models.

**Financial Data Integrity**

Financial operations use database transactions to maintain consistency. Account balances are modified through recorded transactions rather than direct balance updates.

**Code Reusability**

The web application and suspicious-activity console share the same service and data access infrastructure, avoiding duplication of business rules.

---

## Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio with ASP.NET Core development support
- SQL Server
- The Bank database backup provided with the assignment

### Local Setup

1. **Restore the database.**

   Restore the supplied Bank database backup to your local SQL Server instance. The backup contains the existing banking tables and sample data.

2. **Configure the connection string.**

   Open [Web/appsettings.json](Web/appsettings.json) and verify `ConnectionStrings:DefaultConnection`.

   Update the connection string if your SQL Server instance or restored database name differs from the provided configuration.

3. **Open the solution.**

   Open [Bank.slnx](Bank.slnx) in Visual Studio.

4. **Start the application.**

   Set **Web** as the startup project, select the **https** launch profile, and press **F5**.

   The web application applies the required EF Core migrations during startup.

5. **Sign in.**

   Use a provisioned Administrator or Cashier account to access the protected banking functionality.

   Contact the maintainer privately if demo credentials are required.

---

## Suspicious Activity Scanner

The suspicious-activity detection system can be executed either through the console application or the administrator web interface.

### Console Application

1. Open the solution in Visual Studio.
2. Select **SuspiciousActivity.Scanner** as the startup project.
3. Press **F5** to execute the scan.

The scanner reads the same `DefaultConnection` configuration from `Web/appsettings.json` during local Visual Studio runs.

The connection string can also be provided through the `ConnectionStrings__DefaultConnection` environment variable.

Reports are generated in `SuspiciousActivity.Scanner/Reports`.

The console displays the output directory after execution.

### Web Administration

1. Sign in with an Administrator account.
2. Navigate to **Suspicious Activity → Scan and Reports**.
3. Select **Run Scan**.
4. Review the scan summary and download the generated reports.

On Azure, report files are stored in a private, persistent directory configured through the `SuspiciousActivity__ReportsPath` application setting.

### Incremental Processing

To avoid repeatedly processing the entire transaction database, the scanner stores a database-specific checkpoint recording the last transaction ID covered by a successful scan.

Subsequent scans process only newer transactions while retaining the historical context necessary to evaluate the multi-day transaction-volume rule.

This allows the system to generate reports containing newly detected suspicious transactions without repeatedly reporting previously processed records.

---

## Deployment

The application uses the following Azure services and settings.

- **Azure App Service** for hosting the ASP.NET Core MVC application.
- **Azure SQL Database** for persistent data storage.
- **Azure App Service configuration** for environment-specific settings and report storage.

[View Nordhaven Bank on Azure](https://bankapp-dani-school-btaqeaege7cufjcq.swedencentral-01.azurewebsites.net/)

---

## About This Project

Nordhaven Bank was developed independently as part of the Advanced C# course in the **Systemutvecklare .NET** program at YH Akademin, Sweden.

The project focuses on applying real-world software development principles to a banking administration scenario, including maintainable architecture, financial data integrity, authentication, validation, usability, and deployment.

Beyond the functional requirements, additional attention was given to the user experience through custom branding, a cohesive interface, confirmation workflows, detailed receipts, and intuitive navigation.

The application is intended for educational and portfolio demonstration purposes only.

---

## Author

**Dannell Bayer**

Designed and developed as an individual full-stack .NET project.

[Portfolio](https://dannellbayer.com) · [LinkedIn](https://www.linkedin.com/in/dannell-bayer/)
