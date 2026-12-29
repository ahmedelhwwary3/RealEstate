# RealEstate Management System

A Windows desktop application for running a small real-estate business: buildings and
apartments, sales and rental contracts with installment schedules, receipts, purchases and
stock, expenses, and reporting. Built with .NET 8, WinForms and SQL Server.

The UI text is Arabic.

## What the system does

**Properties**

- Buildings with construction status, and apartments inside them with finishing type,
  construction status and block status (sale / rent / owner as a flags enum).
- Apartment and building details screens, with the apartment's current contract history.

**Sales**

- Sales contracts on apartments, either cash or installments, with an installment schedule
  generated per contract.
- Receipts recorded against a person, then allocated to a specific installment
  (`ReceiptAllocations`), so one payment can cover several installments.
- Sale installment tracking with due date, paid amount and remaining amount.

**Rentals**

- Rental contracts with deposit and periodic installments, and the same receipt/allocation
  flow used for rentals.

**Purchases, suppliers and stock**

- Items with category and unit, purchase invoices with line items, supplier payments and
  allocations of those payments to invoices.
- Material issues: stock taken out of the warehouse and charged to a building, with the
  issue lines per item.

**Expenses**

- Expenses recorded per building with a category (salaries, utilities, maintenance, and so on).

**People and users**

- People records shared by buyers, tenants and suppliers. A person's role comes from the
  contracts and invoices that reference them, not from a role column.
- Users with two types (admin, employee), active/inactive state, BCrypt password hashes, and
  a login session.

**Reporting**

- Sales, purchases and rental-deposit dashboards, building profitability, apartment status,
  item movements, purchase invoice balances, sale and rental installment balances, all
  filterable by date range.
- Excel export through ClosedXML.

## Architecture

Three projects, one solution (`RealEstate.slnx`):

| Project | Target | Role |
| --- | --- | --- |
| `RealEstate` | net8.0-windows, WinForms | Presentation: forms, dialogs, DI container, `appsettings.json` |
| `BusinessLayer` | net8.0 | Services per aggregate (`ApartmentService`, `SalesContractService`, `ReceiptService`, ...) behind interfaces |
| `DataAccessLayer` | net8.0 | EF Core `RealEstateDbContext`, entities, enums, repositories, DTOs, view models, `DBManager` |

Dependencies flow one way: `RealEstate` -> `BusinessLayer` -> `DataAccessLayer`.

Wiring is done in `RealEstate/Program.cs` with `Microsoft.Extensions.DependencyInjection`:
every repository, service and form is registered there, and forms are resolved from the
container instead of being constructed with `new`. The connection string is read from
`RealEstate/appsettings.json` and used both for the `DbContext` and for a scoped
`IDbConnection` (SqlConnection) that the query classes use.

Each feature folder follows the same layout: `Entity` in `DataAccessLayer/Entities`,
`I<X>Repository` + `<X>Repository` for writes and simple reads, `<X>Query` for the reporting
queries, `I<X>Service` + `<X>Service` for validation and orchestration, and the forms under
`RealEstate/<Feature>`.

## Stack

- .NET 8 (WinForms UI, class libraries for the other two layers)
- Entity Framework Core 8 with SQL Server provider
- Dapper, used through `DBManager` for the stored-procedure based reads
- SQL Server (schema, views, stored procedures, function in `Data base Scripts`)
- BCrypt.Net-Next for password hashing
- ClosedXML for Excel export
- FluentValidation (referenced in the UI project)
- Microsoft.Extensions.Configuration for `appsettings.json`

## Engineering decisions worth noting

- **Balances are computed, never stored.** Installment paid amounts, remaining amounts and
  overdue flags come from SQL views (`vw_SaleInstallmentBalances`,
  `vw_RentalContractStatus`, ...) that aggregate `ReceiptAllocations` with `OUTER APPLY`.
  Nothing in the schema keeps a running balance column that could drift.
- **Documents are deleted, master data is deactivated.** Contracts, receipts, invoices and
  their lines are hard-deleted; people, buildings, apartments and items carry `IsActive` so
  history stays readable.
- **Enums are stored as `TINYINT` and the C# enum is the source of truth**, documented at the
  top of `01_core.sql`. This keeps the database readable in SSMS without losing type safety in
  C#.
- **Reads that need aggregation go through stored procedures, not LINQ.** The report and
  overview screens call `sp_GetBuildingProfitabilityReport`,
  `sp_GetSalesOverview`, `sp_GetItemMovementsReport` and friends via `DBManager`, which wraps
  Dapper's `QueryMultiple` / `ExecuteList`. Simple CRUD goes through EF Core repositories.
- **One service per aggregate, interfaces everywhere.** Controllers are forms here, but the
  same layering discipline applies: forms talk to `I<X>Service`, services talk to
  `I<X>Repository`.
- **Login checks the password with BCrypt and then checks the account state**, returning a
  distinguishable message for wrong credentials, inactive account and unreachable server
  (`AuthenticationService`).

## How to run

Requirements: Windows, .NET 8 SDK, SQL Server (the committed connection string assumes
`.\SQLEXPRESS` with Windows authentication).

1. Create the database and objects, in this order, against SQL Server:
   - `Data base Scripts/01_core.sql` (schema, constraints, indexes)
   - `Data base Scripts/02_DataSeed.sql` (demo data)
   - `Data base Scripts/03_StoredProcedures.sql`
   - `Data base Scripts/04_views.sql`
   - `Data base Scripts/05_Functions.sql`
2. Set the connection string in `RealEstate/appsettings.json`
   (`ConnectionStrings:RealEstateDb`). The default is
   `Server=.\SQLEXPRESS;Database=RealEstateManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True`.
3. Build and run:

   ```bash
   dotnet build RealEstate.slnx
   dotnet run --project RealEstate
   ```

4. Log in with one of the users created by the seed script. Every seeded user shares the same
   BCrypt hash, so the password is the same for all of them.

## What is in the database scripts

| Script | Contents |
| --- | --- |
| `01_core.sql` | Creates `RealEstateManagementDb` and 19 tables: `Users`, `People`, `Buildings`, `Apartments`, `SalesContracts`, `SaleInstallments`, `RentalContracts`, `RentalInstallments`, `Receipts`, `ReceiptAllocations`, `Expenses`, `Items`, `PurchaseInvoices`, `PurchaseInvoiceItems`, `SupplierPayments`, `SupplierPaymentAllocations`, `MaterialIssues`, `MaterialIssueItems`, `Settings`. Includes the enum reference table in the header comment, primary/foreign keys, check constraints and indexes. |
| `02_DataSeed.sql` | Demo data: 18 users with realistic created/modified timestamps, people, buildings, apartments, contracts, installments, receipts and inventory rows, so every screen has something to show. |
| `03_StoredProcedures.sql` | 12 procedures: `sp_GetApartmentStatusReport`, `sp_GetBuildingProfitabilityReport`, `sp_GetItemMovementsReport`, `sp_GetPurchaseInvoiceBalancesReport`, `sp_GetRentalInstallmentBalancesReport`, `sp_GetSalesContractBalancesReport`, `sp_GetSalesOverview`, `sp_GetPurchasesOverview`, `sp_GetPurchasedItems`, `sp_GetSaleInstallments`, `sp_SearchPurchaseInvoices`, `sp_GetReportDateRange`. Each takes optional date-range parameters so the report screens filter on the server. |
| `04_views.sql` | Four reporting views: `vw_SaleInstallmentBalances`, `vw_RentalContractStatus`, `vw_SalesOverviewByBuilding`, `vw_InstallmentsOverviewByBuilding`. Overdue is exposed as a flag; it never blocks an operation. |
| `05_Functions.sql` | `fn_IsDateInRange`, the shared date-range predicate used by the report filters. |

## Notes

- No automated tests in the repository. Verification was manual, form by form.
- The app is Windows-only by design (WinForms).
