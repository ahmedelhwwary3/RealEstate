


/* =========================================================
   1) Building Profitability Report
   ========================================================= */
USE [RealEstateManagementDb]
GO
/****** Object:  StoredProcedure [dbo].[sp_GetBuildingProfitabilityReport]    Script Date: 11/25/2026 7:14:09 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[sp_GetBuildingProfitabilityReport]
    @BuildingId BIGINT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

     

    SELECT
        BuildingId,
        BuildingName,
        TransactionDate= TransactionDate,

        SalesCollected = SUM(SalesCollected),
        RentCollected = SUM(RentCollected),
        MaterialsCost = SUM(MaterialsCost),
        ExpensesTotal = SUM(ExpensesTotal),
        Profit = SUM(Profit)

    FROM dbo.vw_BuildingProfitability
    WHERE  dbo.fn_IsDateInRange(TransactionDate, @StartDate, @EndDate) = 1
    AND @BuildingId IS NULL OR BuildingId=@BuildingId

    GROUP BY BuildingId, BuildingName,TransactionDate
    ORDER BY BuildingName,TransactionDate;
END;



/* =========================================================
   2) Apartment Status Report
   تقرير الحالة الحالية، وليس الحالة التاريخية.
   StartDate و EndDate غير مستخدمين لأن الـ View
   يعتمد على الحالة الحالية باستخدام GETDATE().
   ========================================================= */

CREATE OR ALTER PROCEDURE dbo.sp_GetApartmentStatusReport
    @BuildingId BIGINT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  ApartmentId,
            BuildingId,
            BuildingName,
            FloorNumber,
            ApartmentNumber, 
            ConstructionStatus, 
            IsActive,
            Area,
            RoomsCount,
            BathroomsCount,
            FinishingType,
            CreatedAt
    FROM dbo.vw_ApartmentStatus
    WHERE
        (@BuildingId IS NULL OR BuildingId = @BuildingId)
        AND
        (
            @StartDate IS NULL OR CreatedAt >= @StartDate 
        )
        AND (@EndDate is null or CreatedAt <= @EndDate)
    ORDER BY
        BuildingName,
        FloorNumber,
        ApartmentNumber;
END;
GO




/* =========================================================
   3) Item Stock Report
   - OpeningQuantity: رصيد أول الفترة.
   - PurchasedDuringPeriod: الكمية المشتراة خلال الفترة.
   - IssuedDuringPeriod: الكمية المصروفة خلال الفترة.
   - ClosingQuantity: الرصيد حتى نهاية الفترة.

   ملاحظة: المخزون مركزي والمشتريات غير مرتبطة بعمارة،
   لذلك @BuildingId لا يفلتر هذا التقرير.
   ========================================================= */
 USE [RealEstateManagementDb]
GO
/****** Object:  StoredProcedure [dbo].[sp_GetItemMovementsReport]    Script Date: 11/25/2026 11:28:31 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create or ALTER   PROCEDURE [dbo].[sp_GetItemMovementsReport]
    @StartDate   DATE   = NULL,
    @EndDate     DATE   = NULL,
    @BuildingId BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @From DATE = ISNULL(@StartDate, '19000101');
    DECLARE @To   DATE = ISNULL(@EndDate, CAST(GETDATE() AS DATE));

    IF @From > @To
        THROW 50001, N'تاريخ البداية أكبر من تاريخ النهاية.', 1;

    /* Purchases */
    SELECT
        m.MovementType,
        m.TransactionDate,

        m.ItemId,
        m.ItemName,
        m.Category,
        m.Unit,

        BuildingId = CAST(NULL AS BIGINT),
        BuildingName = CAST(NULL AS NVARCHAR(200)),

        ApartmentId = CAST(NULL AS BIGINT),
        ApartmentNumber = CAST(NULL AS NVARCHAR(50)),

        Quantity = m.QuantityIn,
        TotalCost = m.CostIn

    FROM dbo.vw_ItemMovements m
    WHERE m.MovementType = 1 AND  (@BuildingId IS NULL OR BuildingId = @BuildingId)
     AND dbo.fn_IsDateInRange(TransactionDate, @StartDate, @EndDate) = 1

    UNION ALL

    /* Issued Materials */
    SELECT
        m.MovementType ,
        m.TransactionDate,

        m.ItemId,
        m.ItemName,
        m.Category,
        m.Unit,

        m.BuildingId,
        b.BuildingName,

        m.ApartmentId,
        a.ApartmentNumber,

        Quantity = m.QuantityOut,
        TotalCost = m.CostOut

    FROM dbo.vw_ItemMovements m
    JOIN dbo.Buildings b
        ON b.BuildingId = m.BuildingId
    LEFT JOIN dbo.Apartments a
        ON a.ApartmentId = m.ApartmentId

    WHERE m.MovementType = 2 
      AND dbo.fn_IsDateInRange(m.TransactionDate, @StartDate, @EndDate) = 1
      AND (@BuildingId IS NULL OR m.BuildingId = @BuildingId)

    ORDER BY TransactionDate, ItemName;
END;



/* =========================================================
   4) Sales Contract Balances Report
   العقود حسب تاريخ التعاقد.
   الأرصدة المعروضة هي الأرصدة الحالية وليست رصيدًا تاريخيًا
   في نهاية الفترة.
   ========================================================= */

CREATE OR ALTER PROCEDURE dbo.sp_GetSalesContractBalancesReport
    @BuildingId BIGINT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FromDate DATE =
        ISNULL(CONVERT(DATE, @StartDate), '19000101');

    DECLARE @ToDateExclusive DATE =
        DATEADD(DAY, 1, CONVERT(DATE, ISNULL(@EndDate, GETDATE())));

    SELECT
        SalesContractId,
        ContractDate,
        BuildingId,
        BuildingName,
        ApartmentId,
        ApartmentNumber,
        PersonId,
        CustomerName,
        CustomerPhone, 
        ContractPrice,
        DownPayment,
        DownPaymentPaid,
        InstallmentsTotal,
        InstallmentsPaid,
        TotalPaid,
        RemainingAmount,
        IsCompleted 
        

    FROM dbo.vw_SalesContractBalances
   WHERE  dbo.fn_IsDateInRange(ContractDate, @StartDate, @EndDate) = 1 
  AND (@BuildingId IS NULL OR BuildingId = @BuildingId)

    ORDER BY ContractDate DESC, SalesContractId DESC;
END;
GO


/* =========================================================
   5) Rental Installment Balances Report
   الفلترة بالتاريخ حسب DueDate.
   ========================================================= */

CREATE OR ALTER PROCEDURE dbo.sp_GetRentalInstallmentBalancesReport
    @BuildingId BIGINT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FromDate DATE =
        ISNULL(CONVERT(DATE, @StartDate), '19000101');

    DECLARE @ToDateExclusive DATE =
        DATEADD(DAY, 1, CONVERT(DATE, ISNULL(@EndDate, GETDATE())));

    SELECT
        RentalInstallmentId,
        RentalContractId,
        BuildingId,
        BuildingName,
        ApartmentId,
        ApartmentNumber,
        PersonId,
        CustomerName,
        CustomerPhone,
        InstallmentNumber,
        PeriodStartDate,
        PeriodEndDate,
        DueDate,
        Amount,
        PaidAmount,
        RemainingAmount,
        IsOverdue

    FROM dbo.vw_RentalInstallmentBalances
    WHERE  dbo.fn_IsDateInRange(DueDate, @StartDate, @EndDate) = 1 
      AND (@BuildingId IS NULL OR BuildingId = @BuildingId)

    ORDER BY DueDate, BuildingName, ApartmentNumber;
END;
GO


/* =========================================================
   6) Purchase Invoice Balances Report
   الفلترة بالتاريخ حسب InvoiceDate.
   @BuildingId لا يطبق لأن فواتير الشراء مركزية
   وغير مرتبطة بعمارة في التصميم الحالي.
   ========================================================= */

CREATE OR ALTER PROCEDURE dbo.sp_GetPurchaseInvoiceBalancesReport
    @BuildingId BIGINT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FromDate DATE =
        ISNULL(CONVERT(DATE, @StartDate), '19000101');

    DECLARE @ToDateExclusive DATE =
        DATEADD(DAY, 1, CONVERT(DATE, ISNULL(@EndDate, GETDATE())));

    SELECT
        PurchaseInvoiceId,
        InvoiceDate,
        PersonId,
        SupplierName,
        SupplierInvoiceNumber,
        SubTotal,
        DiscountAmount,
        AdditionalCosts,
        TotalAmount,
        PaidAmount,
        RemainingAmount

    FROM dbo.vw_PurchaseInvoiceBalances  
    WHERE   dbo.fn_IsDateInRange(InvoiceDate, @StartDate, @EndDate) = 1 

    ORDER BY InvoiceDate DESC, PurchaseInvoiceId DESC;
END;
GO





CREATE OR ALTER PROCEDURE dbo.sp_GetSalesOverview
    @BuildingId      BIGINT = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    /* ---------- Result set 1: Sales + Collections ---------- */
    SELECT
    ContractsCount            = ISNULL(SUM(ContractsCount), 0),
    TotalContractsValue       = ISNULL(SUM(TotalContractsValue), 0),

    CashContractsCount        = ISNULL(SUM(CashContractsCount), 0),
    CashContractsValue        = ISNULL(SUM(CashContractsValue), 0),
    InstallmentContractsCount = ISNULL(SUM(InstallmentContractsCount), 0),
    InstallmentContractsValue = ISNULL(SUM(InstallmentContractsValue), 0),

    CashValuePercentage = ISNULL(CAST(
        SUM(CashContractsValue) * 100.0 / NULLIF(SUM(TotalContractsValue), 0)
        AS DECIMAL(5,2)), 0),
    InstallmentValuePercentage = ISNULL(CAST(
        SUM(InstallmentContractsValue) * 100.0 / NULLIF(SUM(TotalContractsValue), 0)
        AS DECIMAL(5,2)), 0),

    DownPaymentCollected      = ISNULL(SUM(DownPaymentCollected), 0),
    InstallmentsCollected     = ISNULL(SUM(InstallmentsCollected), 0),
    TotalCollected            = ISNULL(SUM(TotalCollected), 0),
    TotalRemaining            = ISNULL(SUM(TotalRemaining), 0)
FROM dbo.vw_SalesOverviewByBuilding
WHERE (@BuildingId IS NULL OR BuildingId = @BuildingId)
OPTION (RECOMPILE);

    /* ---------- Result set 2: Installments ---------- */
    SELECT
    TotalInstallmentsCount      = ISNULL(SUM(TotalInstallmentsCount), 0),
    PaidInstallmentsCount       = ISNULL(SUM(PaidInstallmentsCount), 0),
    UnpaidInstallmentsCount     = ISNULL(SUM(UnpaidInstallmentsCount), 0),
    OverdueInstallmentsCount    = ISNULL(SUM(OverdueInstallmentsCount), 0),

    TotalInstallmentsAmount     = ISNULL(SUM(TotalInstallmentsAmount), 0),
    PaidInstallmentsAmount      = ISNULL(SUM(PaidInstallmentsAmount), 0),
    RemainingInstallmentsAmount = ISNULL(SUM(RemainingInstallmentsAmount), 0),
    OverdueInstallmentsAmount   = ISNULL(SUM(OverdueInstallmentsAmount), 0),

    ContractsRemainingAmount    = ISNULL((SELECT SUM(s.TotalRemaining)
                                          FROM dbo.vw_SalesOverviewByBuilding s
                                          WHERE (@BuildingId IS NULL OR s.BuildingId = @BuildingId)), 0)
FROM dbo.vw_InstallmentsOverviewByBuilding
WHERE (@BuildingId IS NULL OR BuildingId = @BuildingId)
OPTION (RECOMPILE);

    /* ---------- Result set 3: Top overdue installments ---------- */
    SELECT  
        SaleInstallmentId,
        SalesContractId,
        BuildingName,
        ApartmentNumber,
        CustomerName,
        CustomerPhone,
        InstallmentNumber,
        DueDate,
        RemainingAmount,
        DaysOverdue
    FROM dbo.vw_SaleInstallmentDetails
    WHERE IsOverdue = 1
      AND (@BuildingId IS NULL OR BuildingId = @BuildingId)
    ORDER BY DaysOverdue DESC, RemainingAmount DESC
    OPTION (RECOMPILE);
END;
GO


-- Test:
-- EXEC dbo.sp_GetSalesOverview; 









----------------------------------------
-- 2. Supplier Payments Overview
----------------------------------------

USE [RealEstateManagementDb]
GO
/****** Object:  StoredProcedure [dbo].[sp_GetPurchasesOverview] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[sp_GetPurchasesOverview]
AS
BEGIN
    SET NOCOUNT ON;

    ----------------------------------------
    -- 1. Purchasing Overview
    ----------------------------------------

    SELECT
        COUNT(*) AS TotalPurchaseInvoicesCount,

        COALESCE(SUM(v.TotalAmount), 0)
            AS TotalPurchaseInvoicesValue,

        (
            SELECT COUNT(*)
            FROM
            (
                SELECT p.PersonId
                FROM People p
                INNER JOIN vw_PurchaseInvoiceBalances vw
                    ON vw.PersonId = p.PersonId
                GROUP BY p.PersonId
            ) Suppliers
        ) AS TotalSuppliersCount

    FROM vw_PurchaseInvoiceBalances v;


    ----------------------------------------
    -- 2. Supplier Payments Overview
    ----------------------------------------

    SELECT

        -- Total actual paid amount
        COALESCE(SUM(v.PaidAmount), 0)
            AS TotalSupplierPaymentsValue,


        -- Fully Paid Invoices
        COUNT(CASE
            WHEN v.RemainingAmount = 0
            THEN 1
        END) AS PaidInvoicesCount,

        COALESCE(SUM(CASE
            WHEN v.RemainingAmount = 0
            THEN v.TotalAmount
            ELSE 0
        END), 0) AS PaidInvoicesValue,

        CAST(
            COALESCE(
                SUM(CASE
                    WHEN v.RemainingAmount = 0
                    THEN v.TotalAmount
                    ELSE 0
                END) * 100.0 / NULLIF(SUM(v.TotalAmount), 0),
                0
            ) AS DECIMAL(5,2)
        ) AS PaidInvoicesPercentage,


        -- Partially Paid Invoices
        COUNT(CASE
            WHEN v.PaidAmount > 0
             AND v.RemainingAmount > 0
            THEN 1
        END) AS PartiallyPaidInvoicesCount,

        COALESCE(SUM(CASE
            WHEN v.PaidAmount > 0
             AND v.RemainingAmount > 0
            THEN v.TotalAmount
            ELSE 0
        END), 0) AS PartiallyPaidInvoicesValue,

        CAST(
            COALESCE(
                SUM(CASE
                    WHEN v.PaidAmount > 0
                     AND v.RemainingAmount > 0
                    THEN v.TotalAmount
                    ELSE 0
                END) * 100.0 / NULLIF(SUM(v.TotalAmount), 0),
                0
            ) AS DECIMAL(5,2)
        ) AS PartiallyPaidInvoicesPercentage,


        -- Completely Unpaid Invoices
        COUNT(CASE
            WHEN v.PaidAmount = 0
            THEN 1
        END) AS UnpaidInvoicesCount,

        COALESCE(SUM(CASE
            WHEN v.PaidAmount = 0
            THEN v.TotalAmount
            ELSE 0
        END), 0) AS UnpaidInvoicesValue,

        CAST(
            COALESCE(
                SUM(CASE
                    WHEN v.PaidAmount = 0
                    THEN v.TotalAmount
                    ELSE 0
                END) * 100.0 / NULLIF(SUM(v.TotalAmount), 0),
                0
            ) AS DECIMAL(5,2)
        ) AS UnpaidInvoicesPercentage,


        -- Total Percentage
        CAST(
            CASE
                WHEN COALESCE(SUM(v.TotalAmount), 0) = 0
                THEN 0
                ELSE 100.00
            END AS DECIMAL(5,2)
        ) AS TotalInvoicesPercentage,


        -- Outstanding Purchase Balances
        COALESCE(SUM(v.RemainingAmount), 0)
            AS OutstandingPurchaseBalances

    FROM vw_PurchaseInvoiceBalances v;


    ----------------------------------------
    -- 3. Inventory Overview
    ----------------------------------------

 SELECT
    COUNT(*) AS TotalItemsCount,

    COALESCE(SUM(v.QuantityIn), 0)
        AS AvailableStock

FROM vw_ItemMovements v;

END;
GO








 
CREATE OR ALTER PROCEDURE dbo.sp_GetReportDateRange
(
    @BuildingId BIGINT = NULL,
    @ReportType TINYINT
)
AS
BEGIN
          SET NOCOUNT ON;

    DECLARE @MinDate DATE = NULL;
    DECLARE @MaxDate DATE = NULL;

    -- Building Profitability
    IF @ReportType = 0
    BEGIN
        SELECT
            @MinDate = MIN(CAST(TransactionDate AS DATE)),
            @MaxDate = MAX(CAST(TransactionDate AS DATE))
        FROM dbo.vw_BuildingProfitability
        WHERE
            (@BuildingId IS NULL OR BuildingId = @BuildingId);
    END

    -- Apartment Status (Current Snapshot)
    ELSE IF @ReportType = 1
    BEGIN 
        SELECT
            @MinDate = MIN(CAST(vw_ApartmentStatus.CreatedAt AS DATE)),
            @MaxDate = MAX(CAST(vw_ApartmentStatus.CreatedAt AS DATE))
        FROM dbo.vw_ApartmentStatus
        WHERE
            (@BuildingId IS NULL OR vw_ApartmentStatus.BuildingId = @BuildingId);
    END

    -- Inventory Stock
    ELSE IF @ReportType = 2
    BEGIN
        SELECT
            @MinDate = MIN(CAST(TransactionDate AS DATE)),
            @MaxDate = MAX(CAST(TransactionDate AS DATE))
        FROM dbo.vw_ItemMovements;
    END

    -- Sales Contract Balances
    ELSE IF @ReportType = 3
    BEGIN
        SELECT
            @MinDate = MIN(CAST(ContractDate AS DATE)),
            @MaxDate = MAX(CAST(ContractDate AS DATE))
        FROM dbo.vw_SalesContractBalances
        WHERE
            (@BuildingId IS NULL OR BuildingId = @BuildingId);
    END

    -- Rental Installment Balances
    ELSE IF @ReportType = 4
    BEGIN
        SELECT
            @MinDate = MIN(CAST(DueDate AS DATE)),
            @MaxDate = MAX(CAST(DueDate AS DATE))
        FROM dbo.vw_RentalInstallmentBalances
        WHERE
            (@BuildingId IS NULL OR BuildingId = @BuildingId);
    END

    -- Purchase Invoice Balances
    ELSE IF @ReportType = 5
    BEGIN
        SELECT
            @MinDate = MIN(CAST(InvoiceDate AS DATE)),
            @MaxDate = MAX(CAST(InvoiceDate AS DATE))
        FROM dbo.vw_PurchaseInvoiceBalances;
    END

    ELSE
    BEGIN
        THROW 50001, 'Invalid ReportType.', 1;
    END

    SELECT
        @MinDate AS MinDate,
        @MaxDate AS MaxDate;
END
Go











CREATE OR ALTER PROCEDURE dbo.sp_GetSaleInstallments
(
    @MinDate DATE NULL,
    @MaxDate DATE NULL,
    @SearchText NVARCHAR(200) = NULL,
    @InstallmentStatus TINYINT = NULL,
    @BuildingId BIGINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @SearchText = NULLIF(LTRIM(RTRIM(@SearchText)), '');

    SELECT
        SaleInstallmentId,
        SalesContractId,
        InstallmentNumber,
        DueDate,
        DueAmount,
        PaidAmount,
        RemainingAmount,
        PaymentStatus,

        ApartmentId,
        ApartmentNumber,

        BuildingId,
        BuildingName,

        PersonId,
        CustomerName,
        CustomerPhone

    FROM dbo.vw_SaleInstallmentDetails

    WHERE
        dbo.fn_IsDateInRange( DueDate,@MinDate,@MaxDate) = 1   

        AND
        (
            @InstallmentStatus IS NULL
            OR PaymentStatus = @InstallmentStatus
        )

        AND
        (
            @BuildingId IS NULL
            OR BuildingId = @BuildingId
        )

        AND
        (
            @SearchText IS NULL

            OR CustomerName LIKE N'%' + @SearchText + N'%'
            OR CustomerPhone LIKE N'%' + @SearchText + N'%' 
            OR ApartmentNumber LIKE N'%' + @SearchText + N'%'
          OR CAST(SalesContractId AS NVARCHAR(50)) LIKE N'%' + @SearchText + N'%'
        )

    ORDER BY
        DueDate ASC,
        BuildingName,
        ApartmentNumber,
        InstallmentNumber;
END;
GO



CREATE OR ALTER PROCEDURE [dbo].[sp_SearchPurchaseInvoices]
(
    @MinDate DATE = NULL,
    @MaxDate DATE = NULL,
    @SearchText NVARCHAR(100) = NULL,
    @PaymentStatus TINYINT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @SearchText = NULLIF(LTRIM(RTRIM(@SearchText)), N'');

    SELECT
        PI.PurchaseInvoiceId,
        PI.InvoiceDate,
        PI.PersonId,
        PI.SupplierInvoiceNumber,
        PI.DiscountAmount,
        PI.AdditionalCosts,

        COUNT(II.PurchaseInvoiceId) AS ItemsCount,
        ISNULL(SUM(II.LineTotal), 0) AS ItemsTotal,
        ISNULL(Pay.TotalPaid, 0) AS TotalPaid,

        ISNULL(SUM(II.LineTotal), 0)
            - ISNULL(PI.DiscountAmount, 0)
            + ISNULL(PI.AdditionalCosts, 0) AS DueAmount,

        CASE
            WHEN ISNULL(Pay.TotalPaid, 0) = 0 THEN 2
            WHEN ISNULL(Pay.TotalPaid, 0) >= ISNULL(SUM(II.LineTotal), 0)
                 - ISNULL(PI.DiscountAmount, 0)
                 + ISNULL(PI.AdditionalCosts, 0) THEN 0
            ELSE 1
        END AS PaymentStatus

    FROM dbo.PurchaseInvoices PI

    INNER JOIN dbo.People P
        ON P.PersonId = PI.PersonId

    LEFT JOIN dbo.PurchaseInvoiceItems II
        ON II.PurchaseInvoiceId = PI.PurchaseInvoiceId

    LEFT JOIN
    (
        SELECT PurchaseInvoiceId, SUM(Amount) AS TotalPaid
        FROM dbo.SupplierPaymentAllocations
        GROUP BY PurchaseInvoiceId
    ) Pay
        ON Pay.PurchaseInvoiceId = PI.PurchaseInvoiceId

    WHERE
        (@MinDate IS NULL OR PI.InvoiceDate >= @MinDate)
        AND (@MaxDate IS NULL OR PI.InvoiceDate < DATEADD(DAY, 1, @MaxDate))
        AND
        (
            @SearchText IS NULL
            OR CONVERT(NVARCHAR(20), P.PersonId) LIKE N'%' + @SearchText + N'%'
            OR P.Phone LIKE N'%' + @SearchText + N'%'
            OR P.FullName LIKE N'%' + @SearchText + N'%'
            OR PI.SupplierInvoiceNumber LIKE N'%' + @SearchText + N'%'
        )

    GROUP BY
        PI.PurchaseInvoiceId,
        PI.InvoiceDate,
        PI.PersonId,
        PI.SupplierInvoiceNumber,
        PI.DiscountAmount,
        PI.AdditionalCosts,
        Pay.TotalPaid

    HAVING
        @PaymentStatus IS NULL
        OR @PaymentStatus =
            CASE
                WHEN ISNULL(Pay.TotalPaid, 0) = 0 THEN 2
                WHEN ISNULL(Pay.TotalPaid, 0) >= ISNULL(SUM(II.LineTotal), 0)
                     - ISNULL(PI.DiscountAmount, 0)
                     + ISNULL(PI.AdditionalCosts, 0) THEN 0
                ELSE 1
            END

    ORDER BY PI.PurchaseInvoiceId DESC;
END;
GO








CREATE OR ALTER PROCEDURE dbo.SP_GetPurchasedItems
(
    @SearchText NVARCHAR(200) = NULL,
    @Category INT = NULL,
    @IsActive BIT = NULL,
    @MinDate DATE = NULL,
    @MaxDate DATE = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @SearchText = NULLIF(LTRIM(RTRIM(@SearchText)), '');

    SELECT
        PII.PurchaseInvoiceItemId,
        I.ItemName,
        I.Category,
        I.Unit,
        PII.Quantity,
        PII.UnitCost,
        PII.LineTotal,
        PI.InvoiceDate AS PurchaseDate,
        PI.SupplierInvoiceNumber AS InvoiceNumber,
        I.IsActive,
        PI.PurchaseInvoiceId,
        I.ItemId,
        P.FullName AS SupplierName,
        P.PersonId AS SupplierId

    FROM dbo.PurchaseInvoiceItems PII

    INNER JOIN dbo.Items I
        ON I.ItemId = PII.ItemId

    INNER JOIN dbo.PurchaseInvoices PI
        ON PI.PurchaseInvoiceId = PII.PurchaseInvoiceId

    INNER JOIN dbo.People P
        ON P.PersonId = PI.PersonId

    WHERE
        (
            @SearchText IS NULL
            OR I.ItemName LIKE N'%' + @SearchText + N'%'
            OR P.FullName LIKE N'%' + @SearchText + N'%'
            OR P.Phone LIKE N'%' + @SearchText + N'%' 
            OR P.NationalId LIKE N'%' + @SearchText + N'%'
            OR PI.SupplierInvoiceNumber LIKE N'%' + @SearchText + N'%'
            OR CONVERT(NVARCHAR(30), P.PersonId) = @SearchText
        )

        AND
        (
            @Category IS NULL
            OR I.Category = @Category
        )

        AND
        (
            @IsActive IS NULL
            OR I.IsActive = @IsActive
        ) 
         AND dbo.fn_IsDateInRange(PI.InvoiceDate, @MinDate, @MaxDate) = 1 

    ORDER BY
        PI.InvoiceDate DESC,
        PII.PurchaseInvoiceItemId DESC;

END
