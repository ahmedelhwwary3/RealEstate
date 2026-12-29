
/* ============================================================
   VIEWS
   "Overdue" is only a flag; it never blocks anything.
   ============================================================ */

/* ---- Sale installments: due / paid / remaining / overdue ---- */

 
Create VIEW dbo.vw_SaleInstallmentBalances
AS
SELECT
    si.SaleInstallmentId,
    si.SalesContractId,
    sc.ApartmentId,
    a.BuildingId,
    sc.PersonId,
    si.InstallmentNumber,
    si.DueDate,
    si.Amount,
    PaidAmount      = ISNULL(p.Paid, 0),
    RemainingAmount = si.Amount - ISNULL(p.Paid, 0),
    IsOverdue = CAST(CASE WHEN si.Amount - ISNULL(p.Paid, 0) > 0
                           AND si.DueDate < CAST(GETDATE() AS DATE)
                          THEN 1 ELSE 0 END AS BIT)
FROM dbo.SaleInstallments si
JOIN dbo.SalesContracts sc ON sc.SalesContractId = si.SalesContractId
JOIN dbo.Apartments a ON a.ApartmentId = sc.ApartmentId
OUTER APPLY (SELECT SUM(ra.Amount) AS Paid
             FROM dbo.ReceiptAllocations ra
             WHERE ra.SaleInstallmentId = si.SaleInstallmentId) p;
GO


/* ============================================================
   2. NEW: vw_SaleInstallmentDetails
   Installments with names. Feeds:
   - OverdueInstallmentItemDto (WHERE IsOverdue = 1)
   - the "Sale Installments Management" grid
   ============================================================ */




SELECT        si.SaleInstallmentId, si.SalesContractId, si.InstallmentNumber, si.DueDate,
si.Amount AS DueAmount, ISNULL(Paid.PaidAmount, 0) AS PaidAmount,
si.Amount - ISNULL(Paid.PaidAmount, 0) AS RemainingAmount, 
 CAST(CASE /* Fully paid*/ WHEN ISNULL(Paid.PaidAmount, 0) >= si.Amount THEN 3 /* Partially paid and overdue*/
 WHEN ISNULL(Paid.PaidAmount, 0) > 0 AND si.DueDate < CONVERT(DATE, SYSUTCDATETIME()) 
                         THEN 5 /* Partially paid and not overdue*/ WHEN ISNULL(Paid.PaidAmount, 0) > 0 THEN 2 /* Unpaid and overdue*/
                         WHEN si.DueDate < CONVERT(DATE, SYSUTCDATETIME()) THEN 4 /* Pending*/ ELSE 1 END AS TINYINT) 
                         AS PaymentStatus,IsOverdue =
    CAST(
        CASE
            WHEN si.DueDate < CONVERT(DATE, SYSUTCDATETIME())
                 AND si.Amount > ISNULL(Paid.PaidAmount, 0)
            THEN 1
            ELSE 0
        END
    AS BIT),

DaysOverdue =
    CASE
        WHEN si.DueDate < CONVERT(DATE, SYSUTCDATETIME())
             AND si.Amount > ISNULL(Paid.PaidAmount, 0)
        THEN DATEDIFF(
            DAY,
            si.DueDate,
            CONVERT(DATE, SYSUTCDATETIME())
        )
        ELSE 0
    END, sc.ContractDate, sc.ContractPrice, sc.ApartmentId, a.ApartmentNumber, a.BuildingId, b.BuildingName, sc.PersonId, p.FullName AS CustomerName, p.Phone AS CustomerPhone
FROM            dbo.SaleInstallments si INNER JOIN
                         dbo.SalesContracts sc ON sc.SalesContractId = si.SalesContractId INNER JOIN
                         dbo.Apartments a ON a.ApartmentId = sc.ApartmentId INNER JOIN
                         dbo.Buildings b ON b.BuildingId = a.BuildingId INNER JOIN
                         dbo.People p ON p.PersonId = sc.PersonId OUTER APPLY
                             (SELECT        SUM(ra.Amount) AS PaidAmount
                                FROM            dbo.ReceiptAllocations ra
                                WHERE        ra.SaleInstallmentId = si.SaleInstallmentId) Paid;



/* ============================================================
   3. NEW: vw_SalesOverviewByBuilding
   One row per building (that has contracts). Feeds:
   - SalesSummaryDto           (ContractsCount, TotalContractsValue, Cash, Installments)
   - CollectionsSummaryDto     (DownPaymentCollected, InstallmentsCollected, TotalCollected, TotalRemaining)
   - InstallmentsSummaryDto.ContractsRemainingAmount (= TotalRemaining)
   ============================================================ */
CREATE VIEW dbo.vw_SalesOverviewByBuilding
AS
SELECT
    BuildingId,

    ContractsCount            = COUNT(*),
    TotalContractsValue       = SUM(ContractPrice),

    CashContractsCount        = SUM(CASE WHEN PaymentType = 1 THEN 1 ELSE 0 END),
    CashContractsValue        = SUM(CASE WHEN PaymentType = 1 THEN ContractPrice ELSE 0 END),
    InstallmentContractsCount = SUM(CASE WHEN PaymentType = 2 THEN 1 ELSE 0 END),
    InstallmentContractsValue = SUM(CASE WHEN PaymentType = 2 THEN ContractPrice ELSE 0 END),

    DownPaymentCollected      = SUM(DownPaymentPaid),
    InstallmentsCollected     = SUM(InstallmentsPaid),
    TotalCollected            = SUM(TotalPaid),
    TotalRemaining            = SUM(RemainingAmount)
FROM dbo.vw_SalesContractBalances
GROUP BY BuildingId;
GO



/* ============================================================
   4. NEW: vw_InstallmentsOverviewByBuilding
   One row per building (that has installments). Feeds InstallmentsSummaryDto.
   ============================================================ */
CREATE VIEW dbo.vw_InstallmentsOverviewByBuilding
AS
SELECT
    BuildingId,

    TotalInstallmentsCount    = COUNT(*),
    PaidInstallmentsCount     = SUM(CASE WHEN RemainingAmount <= 0 THEN 1 ELSE 0 END),
    UnpaidInstallmentsCount   = SUM(CASE WHEN RemainingAmount >  0 THEN 1 ELSE 0 END),
    OverdueInstallmentsCount  = SUM(CASE WHEN IsOverdue = 1 THEN 1 ELSE 0 END),

    TotalInstallmentsAmount     = SUM(Amount),
    PaidInstallmentsAmount      = SUM(PaidAmount),
    RemainingInstallmentsAmount = SUM(RemainingAmount),
    OverdueInstallmentsAmount   = SUM(CASE WHEN IsOverdue = 1 THEN RemainingAmount ELSE 0 END)
FROM dbo.vw_SaleInstallmentBalances
GROUP BY BuildingId;



GO
 SELECT
    sc.SalesContractId,
    sc.ContractDate,
    sc.ApartmentId,
    a.BuildingId,
    b.BuildingName,
    a.ApartmentNumber,
    sc.PersonId,
    p.FullName AS CustomerName,
    p.Phone AS CustomerPhone,

    PaymentType = CAST(
        CASE
            WHEN EXISTS (
                SELECT 1
                FROM dbo.SaleInstallments si
                WHERE si.SalesContractId = sc.SalesContractId
            )
            THEN 1 -- Installments
            ELSE 0 -- Cash
        END AS TINYINT
    ),

    sc.ContractPrice,
    sc.DownPayment,

    DownPaymentPaid = ISNULL(d.Paid, 0),

    InstallmentsTotal = ISNULL(ins.Total, 0),
    InstallmentsPaid = ISNULL(ins.Paid, 0),

    TotalPaid =
        ISNULL(d.Paid, 0) + ISNULL(ins.Paid, 0),

    RemainingAmount =
        sc.ContractPrice
        - ISNULL(d.Paid, 0)
        - ISNULL(ins.Paid, 0),

    IsCompleted = CAST(
        CASE
            WHEN sc.ContractPrice
                 - ISNULL(d.Paid, 0)
                 - ISNULL(ins.Paid, 0) <= 0
            THEN 1
            ELSE 0
        END AS BIT
    ),

    HasOverdue = CAST(
        CASE
            WHEN ISNULL(ins.OverdueCount, 0) > 0
            THEN 1
            ELSE 0
        END AS BIT
    )

FROM dbo.SalesContracts sc

INNER JOIN dbo.Apartments a
    ON a.ApartmentId = sc.ApartmentId

INNER JOIN dbo.Buildings b
    ON b.BuildingId = a.BuildingId

INNER JOIN dbo.People p
    ON p.PersonId = sc.PersonId

OUTER APPLY (
    SELECT SUM(ra.Amount) AS Paid
    FROM dbo.ReceiptAllocations ra
    WHERE ra.SalesContractId = sc.SalesContractId
) d

OUTER APPLY (
    SELECT
        SUM(si.Amount) AS Total,
        SUM(si.PaidAmount) AS Paid,
        SUM(CASE WHEN si.IsOverdue = 1 THEN 1 ELSE 0 END) AS OverdueCount
    FROM dbo.vw_SaleInstallmentBalances si
    WHERE si.SalesContractId = sc.SalesContractId
) ins;


/* ---- Rental contracts: computed status + deposit + rent balances ----
   ContractStatus: 1 Active | 2 Expired | 3 TerminatedEarly */
CREATE VIEW dbo.vw_RentalContractStatus
AS
SELECT
    rc.RentalContractId,
    rc.ApartmentId,
    a.BuildingId,
    rc.PersonId,
    rc.StartDate,
    rc.EndDate,
    rc.ActualTerminationDate,
    ContractStatus = CAST(CASE
                              WHEN rc.ActualTerminationDate IS NOT NULL THEN 3
                              WHEN rc.EndDate < CAST(GETDATE() AS DATE) THEN 2
                              ELSE 1 END AS TINYINT),
    rc.RentAmount,
    rc.SecurityDepositAgreed,
    DepositCollected = ISNULL(dep.Collected, 0),
    DepositRefunded  = ISNULL(rc.DepositRefundedAmount, 0),
    DepositDeducted  = CASE WHEN rc.DepositSettlementDate IS NULL THEN 0
                            ELSE ISNULL(dep.Collected, 0) - ISNULL(rc.DepositRefundedAmount, 0) END,
    RentTotal     = ISNULL(r.Total, 0),
    RentPaid      = ISNULL(r.Paid, 0),
    RentRemaining = ISNULL(r.Total, 0) - ISNULL(r.Paid, 0),
    HasOverdue    = CAST(CASE WHEN ISNULL(r.OverdueCount, 0) > 0 THEN 1 ELSE 0 END AS BIT)
FROM dbo.RentalContracts rc
JOIN dbo.Apartments a ON a.ApartmentId = rc.ApartmentId
OUTER APPLY (SELECT SUM(ra.Amount) AS Collected
             FROM dbo.ReceiptAllocations ra
             WHERE ra.RentalContractId = rc.RentalContractId) dep
OUTER APPLY (SELECT SUM(b.Amount)     AS Total,
                    SUM(b.PaidAmount) AS Paid,
                    SUM(CASE WHEN b.IsOverdue = 1 THEN 1 ELSE 0 END) AS OverdueCount
             FROM dbo.vw_RentalInstallmentBalances b
             WHERE b.RentalContractId = rc.RentalContractId) r;
GO
 
/* =========================================================
   2) Apartment Status
   تقرير حالة الشقق الحالية، وليس تقريرًا تاريخيًا.
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_ApartmentStatus
AS
SELECT        a.ApartmentId, a.BuildingId, b.BuildingName, a.FloorNumber, a.ApartmentNumber,   a.ConstructionStatus, a.IsActive, a.Area, a.RoomsCount, a.BathroomsCount, a.FinishingType, a.CreatedAt
FROM            dbo.Apartments AS a INNER JOIN
                         dbo.Buildings AS b ON b.BuildingId = a.BuildingId
GO

CREATE OR ALTER VIEW dbo.vw_BuildingProfitability
AS
WITH Transactions AS
(
    /* Sales collections: Down payments and sale installments */
    SELECT
        a.BuildingId,
        TransactionDate = CONVERT(DATE, r.ReceiptDate),
        SalesCollected = SUM(ra.Amount),
        RentCollected = CAST(0 AS DECIMAL(18,2)),
        MaterialsCost = CAST(0 AS DECIMAL(18,2)),
        ExpensesTotal = CAST(0 AS DECIMAL(18,2))
    FROM dbo.ReceiptAllocations ra
    INNER JOIN dbo.Receipts r
        ON r.ReceiptId = ra.ReceiptId
    INNER JOIN dbo.SalesContracts sc
        ON sc.SalesContractId = ra.SalesContractId
    INNER JOIN dbo.Apartments a
        ON a.ApartmentId = sc.ApartmentId
    WHERE ra.AllocationType = 1
    GROUP BY a.BuildingId, CONVERT(DATE, r.ReceiptDate)

    UNION ALL

    SELECT
        a.BuildingId,
        CONVERT(DATE, r.ReceiptDate),
        SUM(ra.Amount),
        0, 0, 0
    FROM dbo.ReceiptAllocations ra
    INNER JOIN dbo.Receipts r
        ON r.ReceiptId = ra.ReceiptId
    INNER JOIN dbo.SaleInstallments si
        ON si.SaleInstallmentId = ra.SaleInstallmentId
    INNER JOIN dbo.SalesContracts sc
        ON sc.SalesContractId = si.SalesContractId
    INNER JOIN dbo.Apartments a
        ON a.ApartmentId = sc.ApartmentId
    WHERE ra.AllocationType = 2
    GROUP BY a.BuildingId, CONVERT(DATE, r.ReceiptDate)

    UNION ALL

    /* Rental installment collections */
    SELECT
        a.BuildingId,
        CONVERT(DATE, r.ReceiptDate),
        0,
        SUM(ra.Amount),
        0, 0
    FROM dbo.ReceiptAllocations ra
    INNER JOIN dbo.Receipts r
        ON r.ReceiptId = ra.ReceiptId
    INNER JOIN dbo.RentalInstallments ri
        ON ri.RentalInstallmentId = ra.RentalInstallmentId
    INNER JOIN dbo.RentalContracts rc
        ON rc.RentalContractId = ri.RentalContractId
    INNER JOIN dbo.Apartments a
        ON a.ApartmentId = rc.ApartmentId
    WHERE ra.AllocationType = 3
    GROUP BY a.BuildingId, CONVERT(DATE, r.ReceiptDate)

    UNION ALL

    /* Issued materials cost */
    SELECT
        mi.BuildingId,
        mi.IssueDate,
        0, 0,
        SUM(mii.TotalCost),
        0
    FROM dbo.MaterialIssues mi
    INNER JOIN dbo.MaterialIssueItems mii
        ON mii.MaterialIssueId = mi.MaterialIssueId
    GROUP BY mi.BuildingId, mi.IssueDate

    UNION ALL

    /* Expenses */
    SELECT
        e.BuildingId,
        e.ExpenseDate,
        0, 0, 0,
        SUM(e.Amount)
    FROM dbo.Expenses e
    GROUP BY e.BuildingId, e.ExpenseDate
)
SELECT
    t.BuildingId,
    b.BuildingName,
    t.TransactionDate,
    SalesCollected = SUM(t.SalesCollected),
    RentCollected = SUM(t.RentCollected),
    MaterialsCost = SUM(t.MaterialsCost),
    ExpensesTotal = SUM(t.ExpensesTotal),
    Profit =
        SUM(t.SalesCollected)
        + SUM(t.RentCollected)
        - SUM(t.MaterialsCost)
        - SUM(t.ExpensesTotal)
FROM Transactions t
INNER JOIN dbo.Buildings b
    ON b.BuildingId = t.BuildingId
GROUP BY
    t.BuildingId,
    b.BuildingName,
    t.TransactionDate;
GO






CREATE OR ALTER VIEW dbo.vw_RentalInstallmentBalances
AS
SELECT
    ri.RentalInstallmentId,
    ri.RentalContractId,

    rc.ApartmentId,
    a.BuildingId,
    b.BuildingName,
    a.ApartmentNumber,

    rc.PersonId,
    p.FullName AS CustomerName,
    p.Phone AS CustomerPhone,

    ri.InstallmentNumber,
    ri.PeriodStartDate,
    ri.PeriodEndDate,
    ri.DueDate,
    ri.Amount,

    PaidAmount = ISNULL(pay.Paid, 0),
    RemainingAmount = ri.Amount - ISNULL(pay.Paid, 0),

    IsOverdue = CAST
    (
        CASE
            WHEN ri.Amount - ISNULL(pay.Paid, 0) > 0
             AND ri.DueDate < CONVERT(DATE, GETDATE())
            THEN 1 ELSE 0
        END
        AS BIT
    )

FROM dbo.RentalInstallments ri
INNER JOIN dbo.RentalContracts rc
    ON rc.RentalContractId = ri.RentalContractId
INNER JOIN dbo.Apartments a
    ON a.ApartmentId = rc.ApartmentId
INNER JOIN dbo.Buildings b
    ON b.BuildingId = a.BuildingId
INNER JOIN dbo.People p
    ON p.PersonId = rc.PersonId

OUTER APPLY
(
    SELECT SUM(ra.Amount) AS Paid
    FROM dbo.ReceiptAllocations ra
    WHERE ra.RentalInstallmentId = ri.RentalInstallmentId
) pay;
GO

 


CREATE OR ALTER VIEW dbo.vw_ItemMovements
AS
/* Purchases */
SELECT
    i.ItemId, i.ItemName, i.Category, i.Unit, i.MinimumStock, i.IsActive,
    TransactionDate = CONVERT(DATE, pi.InvoiceDate),
    MovementType    = CAST(1 AS TINYINT),          -- 1 = Purchase
    BuildingId      = CAST(NULL AS BIGINT),
    ApartmentId     = CAST(NULL AS BIGINT),
    QuantityIn      = CAST(pii.Quantity  AS DECIMAL(18,3)),
    QuantityOut     = CAST(0 AS DECIMAL(18,3)),
    CostIn          = CAST(pii.LineTotal AS DECIMAL(18,2)),
    CostOut         = CAST(0 AS DECIMAL(18,2))
FROM dbo.PurchaseInvoiceItems pii
JOIN dbo.PurchaseInvoices pi ON pi.PurchaseInvoiceId = pii.PurchaseInvoiceId
JOIN dbo.Items i ON i.ItemId = pii.ItemId

UNION ALL

/* Material issues */
SELECT
    i.ItemId, i.ItemName, i.Category, i.Unit, i.MinimumStock, i.IsActive,
    TransactionDate = mi.IssueDate,
    MovementType    = CAST(2 AS TINYINT),          -- 2 = Issue
    BuildingId      = mi.BuildingId,
    ApartmentId     = mi.ApartmentId,
    QuantityIn      = CAST(0 AS DECIMAL(18,3)),
    QuantityOut     = CAST(mii.Quantity  AS DECIMAL(18,3)),
    CostIn          = CAST(0 AS DECIMAL(18,2)),
    CostOut         = CAST(mii.TotalCost AS DECIMAL(18,2))
FROM dbo.MaterialIssueItems mii
JOIN dbo.MaterialIssues mi ON mi.MaterialIssueId = mii.MaterialIssueId
JOIN dbo.Items i ON i.ItemId = mii.ItemId;
GO
 
 



 
CREATE OR ALTER VIEW dbo.vw_PurchaseInvoiceBalances
AS
SELECT
    pi.PurchaseInvoiceId,
    pi.InvoiceDate,
    pi.PersonId,
    p.FullName AS SupplierName,
    pi.SupplierInvoiceNumber,

    SubTotal = ISNULL(lines.SubTotal, 0),
    pi.DiscountAmount,
    pi.AdditionalCosts,

    TotalAmount =
        ISNULL(lines.SubTotal, 0)
        - pi.DiscountAmount
        + pi.AdditionalCosts,

    PaidAmount = ISNULL(pay.Paid, 0),

    RemainingAmount =
        ISNULL(lines.SubTotal, 0)
        - pi.DiscountAmount
        + pi.AdditionalCosts
        - ISNULL(pay.Paid, 0)

FROM dbo.PurchaseInvoices pi
INNER JOIN dbo.People p
    ON p.PersonId = pi.PersonId

OUTER APPLY
(
    SELECT SUM(pii.LineTotal) AS SubTotal
    FROM dbo.PurchaseInvoiceItems pii
    WHERE pii.PurchaseInvoiceId = pi.PurchaseInvoiceId
) lines

OUTER APPLY
(
    SELECT SUM(spa.Amount) AS Paid
    FROM dbo.SupplierPaymentAllocations spa
    WHERE spa.PurchaseInvoiceId = pi.PurchaseInvoiceId
) pay;
GO









CREATE OR ALTER VIEW dbo.vw_SaleInstallmentDetails
AS
SELECT
    si.SaleInstallmentId,
    si.SalesContractId,
    si.InstallmentNumber,
    si.DueDate,

    -- Installment Amounts
    si.Amount AS DueAmount,

    ISNULL(Paid.PaidAmount, 0) AS PaidAmount,

    si.Amount - ISNULL(Paid.PaidAmount, 0) AS RemainingAmount,

    -- Payment Status
    CAST(
        CASE
            -- Fully paid
            WHEN ISNULL(Paid.PaidAmount, 0) >= si.Amount
                THEN 3

            -- Partially paid and overdue
            WHEN ISNULL(Paid.PaidAmount, 0) > 0
                 AND si.DueDate < CONVERT(DATE, SYSDATETIME())
                THEN 5

            -- Partially paid and not overdue
            WHEN ISNULL(Paid.PaidAmount, 0) > 0
                THEN 2

            -- Unpaid and overdue
            WHEN si.DueDate < CONVERT(DATE, SYSDATETIME())
                THEN 4

            -- Pending
            ELSE 1
        END
    AS TINYINT) AS PaymentStatus,

    -- Contract Information
    sc.ContractDate,
    sc.ContractPrice,

    -- Total Contract Payments
    ContractPaid.ContractPaidAmount,

    -- Apartment Information
    sc.ApartmentId,
    a.ApartmentNumber,

    -- Building Information
    a.BuildingId,
    b.BuildingName,

    -- Customer Information
    sc.PersonId,
    p.FullName AS CustomerName,
    p.Phone AS CustomerPhone

FROM dbo.SaleInstallments si

INNER JOIN dbo.SalesContracts sc
    ON sc.SalesContractId = si.SalesContractId

INNER JOIN dbo.Apartments a
    ON a.ApartmentId = sc.ApartmentId

INNER JOIN dbo.Buildings b
    ON b.BuildingId = a.BuildingId

INNER JOIN dbo.People p
    ON p.PersonId = sc.PersonId

-- Current Installment Payments
OUTER APPLY
(
    SELECT
        SUM(ra.Amount) AS PaidAmount
    FROM dbo.ReceiptAllocations ra
    WHERE ra.SaleInstallmentId = si.SaleInstallmentId
      AND ra.AllocationType = 2
) Paid

-- Total Contract Payments (Down Payment + Installment Payments)
OUTER APPLY
(
    SELECT
        ISNULL(SUM(ra.Amount), 0) AS ContractPaidAmount
    FROM dbo.ReceiptAllocations ra
    WHERE ra.SalesContractId = sc.SalesContractId
      AND ra.AllocationType IN (1, 3)
) ContractPaid 
 