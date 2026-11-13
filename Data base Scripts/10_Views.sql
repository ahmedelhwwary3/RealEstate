
USE [RealEstateManagementDb];
GO

/* =========================================================
   1. Apartment Details
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_ApartmentDetails
AS
SELECT
    a.ApartmentId,
    a.BuildingId,
    b.BuildingName,
    a.FloorId,
    f.FloorNumber,
    f.FloorName,
    a.ApartmentNumber,
    a.Area,
    a.RoomsCount,
    a.BathroomsCount,
    a.FinishingTypeId,
    ft.Name AS FinishingTypeName,
    a.ConstructionStatus,
    a.SuggestedSalePrice,
    a.SuggestedRentPrice,
    a.IsBlockedForSale,
    a.IsBlockedForRent,
    a.BlockReason,
    a.IsActive = CASE
        WHEN a.IsDeleted = 1 OR b.IsDeleted = 1 OR b.IsActive = 0
        THEN CAST(0 AS BIT)
        ELSE CAST(1 AS BIT)
    END
FROM dbo.Apartments a
INNER JOIN dbo.Buildings b ON b.BuildingId = a.BuildingId
INNER JOIN dbo.Floors f ON f.FloorId = a.FloorId
LEFT JOIN dbo.FinishingTypes ft ON ft.FinishingTypeId = a.FinishingTypeId
WHERE a.IsDeleted = 0;
GO


/* =========================================================
   2. Sales Contract Balances
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_SalesContractBalances
AS
SELECT
    s.SalesContractId,
    s.ContractNumber,
    s.ContractDate,
    s.ApartmentId,
    s.ApartmentNumberSnapshot,
    s.BuyerNameSnapshot,
    s.ContractPrice,
    s.DownPayment,
    s.ContractStatus,

    ISNULL(p.TotalCollected, 0) AS TotalCollected,

    CASE
        WHEN s.ContractStatus = 2 THEN 0
        ELSE s.ContractPrice - ISNULL(p.TotalCollected, 0)
    END AS RemainingAmount

FROM dbo.SalesContracts s
OUTER APPLY
(
    SELECT SUM(r.Amount) AS TotalCollected
    FROM dbo.Receipts r
    INNER JOIN dbo.ReceiptAllocations ra
        ON ra.ReceiptId = r.ReceiptId
    WHERE ra.SalesContractId = s.SalesContractId
      AND r.ReceiptType IN (1)
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.FinancialReversals fr
          WHERE fr.OriginalDocumentType = 1
            AND fr.OriginalDocumentId = r.ReceiptId
      )
) p;
GO


/* =========================================================
   3. Sale Installment Balances
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_SaleInstallmentBalances
AS
SELECT
    i.SaleInstallmentId,
    i.SalesContractId,
    s.ContractNumber,
    s.BuyerNameSnapshot,
    i.InstallmentNumber,
    i.DueDate,
    i.OriginalAmount,

    ISNULL(p.PaidAmount, 0) AS PaidAmount,

    i.OriginalAmount - ISNULL(p.PaidAmount, 0) AS RemainingAmount,

    CASE
        WHEN i.OriginalAmount <= ISNULL(p.PaidAmount, 0)
            THEN 3
        WHEN GETDATE() > i.DueDate
            THEN 4
        WHEN ISNULL(p.PaidAmount, 0) > 0
            THEN 2
        ELSE 1
    END AS InstallmentStatus

FROM dbo.SaleInstallments i
INNER JOIN dbo.SalesContracts s
    ON s.SalesContractId = i.SalesContractId
OUTER APPLY
(
    SELECT SUM(ra.AllocatedAmount) AS PaidAmount
    FROM dbo.ReceiptAllocations ra
    INNER JOIN dbo.Receipts r
        ON r.ReceiptId = ra.ReceiptId
    WHERE ra.SaleInstallmentId = i.SaleInstallmentId
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.FinancialReversals fr
          WHERE fr.OriginalDocumentType = 1
            AND fr.OriginalDocumentId = r.ReceiptId
      )
) p;
GO


/* =========================================================
   4. Rental Contract Balances
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_RentalContractBalances
AS
SELECT
    r.RentalContractId,
    r.ContractNumber,
    r.ContractDate,
    r.ApartmentId,
    r.ApartmentNumberSnapshot,
    r.TenantNameSnapshot,
    r.StartDate,
    r.EndDate,
    r.RentAmount,
    r.SecurityDepositAgreed,
    r.ContractStatus,

    ISNULL(p.TotalRentCollected, 0) AS TotalRentCollected,

    ISNULL(d.TotalDepositCollected, 0) AS TotalDepositCollected,

    ISNULL(p.TotalRentCollected, 0) AS CollectedRent

FROM dbo.RentalContracts r

OUTER APPLY
(
    SELECT SUM(rc.Amount) AS TotalRentCollected
    FROM dbo.Receipts rc
    INNER JOIN dbo.ReceiptAllocations ra
        ON ra.ReceiptId = rc.ReceiptId
    WHERE ra.RentalContractId = r.RentalContractId
      AND rc.ReceiptType = 4
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.FinancialReversals fr
          WHERE fr.OriginalDocumentType = 1
            AND fr.OriginalDocumentId = rc.ReceiptId
      )
) p

OUTER APPLY
(
    SELECT SUM(rc.Amount) AS TotalDepositCollected
    FROM dbo.Receipts rc
    INNER JOIN dbo.ReceiptAllocations ra
        ON ra.ReceiptId = rc.ReceiptId
    WHERE ra.RentalContractId = r.RentalContractId
      AND rc.ReceiptType = 5
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.FinancialReversals fr
          WHERE fr.OriginalDocumentType = 1
            AND fr.OriginalDocumentId = rc.ReceiptId
      )
) d;
GO


/* =========================================================
   5. Rental Installment Balances
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_RentalInstallmentBalances
AS
SELECT
    i.RentalInstallmentId,
    i.RentalContractId,
    r.ContractNumber,
    r.TenantNameSnapshot,
    i.InstallmentNumber,
    i.PeriodStartDate,
    i.PeriodEndDate,
    i.DueDate,
    i.OriginalAmount,

    ISNULL(p.PaidAmount, 0) AS PaidAmount,

    i.OriginalAmount - ISNULL(p.PaidAmount, 0) AS RemainingAmount,

    CASE
        WHEN i.OriginalAmount <= ISNULL(p.PaidAmount, 0)
            THEN 3
        WHEN GETDATE() > i.DueDate
            THEN 4
        WHEN ISNULL(p.PaidAmount, 0) > 0
            THEN 2
        ELSE 1
    END AS InstallmentStatus

FROM dbo.RentalInstallments i
INNER JOIN dbo.RentalContracts r
    ON r.RentalContractId = i.RentalContractId
OUTER APPLY
(
    SELECT SUM(ra.AllocatedAmount) AS PaidAmount
    FROM dbo.ReceiptAllocations ra
    INNER JOIN dbo.Receipts rc
        ON rc.ReceiptId = ra.ReceiptId
    WHERE ra.RentalInstallmentId = i.RentalInstallmentId
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.FinancialReversals fr
          WHERE fr.OriginalDocumentType = 1
            AND fr.OriginalDocumentId = rc.ReceiptId
      )
) p;
GO


/* =========================================================
   6. Inventory Stock Summary
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_InventoryStock
AS
SELECT
    i.ItemId,
    i.ItemName,
    c.CategoryName,
    u.UnitName,
    i.MinimumStock,
    ISNULL(s.QuantityOnHand, 0) AS QuantityOnHand,
    ISNULL(s.AverageUnitCost, 0) AS AverageUnitCost,
    ISNULL(s.QuantityOnHand, 0) * ISNULL(s.AverageUnitCost, 0) AS StockValue,

    CASE
        WHEN ISNULL(s.QuantityOnHand, 0) <= 0 THEN 3
        WHEN ISNULL(s.QuantityOnHand, 0) <= i.MinimumStock THEN 2
        ELSE 1
    END AS StockStatus

FROM dbo.Items i
INNER JOIN dbo.ItemCategories c
    ON c.ItemCategoryId = i.ItemCategoryId
INNER JOIN dbo.UnitsOfMeasure u
    ON u.UnitId = i.UnitId
LEFT JOIN dbo.ItemStockBalances s
    ON s.ItemId = i.ItemId
WHERE i.IsDeleted = 0;
GO


/* =========================================================
   7. Supplier Balances
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_SupplierBalances
AS
SELECT
    s.SupplierId,
    s.SupplierName,

    ISNULL(pi.TotalPurchases, 0) AS TotalPurchases,
    ISNULL(pr.TotalReturns, 0) AS TotalReturns,
    ISNULL(sp.TotalPayments, 0) AS TotalPayments,

    ISNULL(pi.TotalPurchases, 0)
    - ISNULL(pr.TotalReturns, 0)
    - ISNULL(sp.TotalPayments, 0) AS OutstandingBalance

FROM dbo.Suppliers s

OUTER APPLY
(
    SELECT SUM(TotalAmount) AS TotalPurchases
    FROM dbo.PurchaseInvoices
    WHERE SupplierId = s.SupplierId
) pi

OUTER APPLY
(
    SELECT SUM(TotalAmount) AS TotalReturns
    FROM dbo.PurchaseReturns
    WHERE SupplierId = s.SupplierId
) pr

OUTER APPLY
(
    SELECT SUM(Amount) AS TotalPayments
    FROM dbo.SupplierPayments
    WHERE SupplierId = s.SupplierId
) sp

WHERE s.IsDeleted = 0;
GO


/* =========================================================
   8. Building Financial Summary
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_BuildingFinancialSummary
AS
SELECT
    b.BuildingId,
    b.BuildingName,

    ISNULL(s.SalesCollections, 0) AS SalesCollections,
    ISNULL(r.RentalCollections, 0) AS RentalCollections,
    ISNULL(e.BuildingExpenses, 0) AS BuildingExpenses,
    ISNULL(o.OtherIncome, 0) AS OtherIncome,
    ISNULL(m.MaterialCost, 0) AS MaterialCost,

    ISNULL(s.SalesCollections, 0)
    + ISNULL(r.RentalCollections, 0)
    + ISNULL(o.OtherIncome, 0)
    - ISNULL(e.BuildingExpenses, 0)
    - ISNULL(m.MaterialCost, 0) AS NetResult

FROM dbo.Buildings b

OUTER APPLY
(
    SELECT SUM(r.Amount) AS SalesCollections
    FROM dbo.Receipts r
    INNER JOIN dbo.ReceiptAllocations ra
        ON ra.ReceiptId = r.ReceiptId
    INNER JOIN dbo.SalesContracts sc
        ON sc.SalesContractId = ra.SalesContractId
    WHERE sc.ApartmentId IN
    (
        SELECT ApartmentId
        FROM dbo.Apartments
        WHERE BuildingId = b.BuildingId
    )
      AND r.ReceiptType IN (1, 2, 3)
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.FinancialReversals fr
          WHERE fr.OriginalDocumentType = 1
            AND fr.OriginalDocumentId = r.ReceiptId
      )
) s

OUTER APPLY
(
    SELECT SUM(r.Amount) AS RentalCollections
    FROM dbo.Receipts r
    INNER JOIN dbo.ReceiptAllocations ra
        ON ra.ReceiptId = r.ReceiptId
    INNER JOIN dbo.RentalContracts rc
        ON rc.RentalContractId = ra.RentalContractId
        OR rc.RentalContractId =
           (
               SELECT RentalContractId
               FROM dbo.RentalInstallments
               WHERE RentalInstallmentId = ra.RentalInstallmentId
           )
    WHERE rc.ApartmentId IN
    (
        SELECT ApartmentId
        FROM dbo.Apartments
        WHERE BuildingId = b.BuildingId
    )
      AND r.ReceiptType = 4
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.FinancialReversals fr
          WHERE fr.OriginalDocumentType = 1
            AND fr.OriginalDocumentId = r.ReceiptId
      )
) r

OUTER APPLY
(
    SELECT SUM(Amount) AS BuildingExpenses
    FROM dbo.Expenses
    WHERE BuildingId = b.BuildingId
) e

OUTER APPLY
(
    SELECT SUM(Amount) AS OtherIncome
    FROM dbo.OtherIncomes
    WHERE BuildingId = b.BuildingId
) o

OUTER APPLY
(
    SELECT SUM(TotalCost) AS MaterialCost
    FROM dbo.MaterialIssueItems mi
    INNER JOIN dbo.MaterialIssues m
        ON m.MaterialIssueId = mi.MaterialIssueId
    WHERE m.BuildingId = b.BuildingId
) m;
GO


/* =========================================================
   9. Cash Flow Summary
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_CashFlowSummary
AS
SELECT
    TransactionDate,
    SUM
    (
        CASE
            WHEN Direction = 1 THEN Amount
            ELSE 0
        END
    ) AS TotalCashIn,

    SUM
    (
        CASE
            WHEN Direction = 2 THEN Amount
            ELSE 0
        END
    ) AS TotalCashOut,

    SUM
    (
        CASE
            WHEN Direction = 1 THEN Amount
            ELSE -Amount
        END
    ) AS NetCashFlow

FROM dbo.CashTransactions
GROUP BY TransactionDate;
GO


/* =========================================================
   10. Overdue Sale Installments
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_OverdueSaleInstallments
AS
SELECT *
FROM dbo.vw_SaleInstallmentBalances
WHERE RemainingAmount > 0
  AND DueDate < CAST(GETDATE() AS DATE);
GO


/* =========================================================
   11. Overdue Rental Installments
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_OverdueRentalInstallments
AS
SELECT *
FROM dbo.vw_RentalInstallmentBalances
WHERE RemainingAmount > 0
  AND DueDate < CAST(GETDATE() AS DATE);
GO


/* =========================================================
   12. Verify Views
   ========================================================= */

SELECT name
FROM sys.views
WHERE schema_id = SCHEMA_ID('dbo')
ORDER BY name;
GO
