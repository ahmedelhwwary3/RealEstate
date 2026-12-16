
INSERT INTO dbo.Users
(
    Username,
    PasswordHash,
    FullName,
    UserType,
    IsActive,
    CreatedAt,
    ModifiedAt
)
VALUES
('user1',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 1 - Active Admin',                 1, 1, DATEADD(DAY, -180, SYSDATETIME()), NULL),
('user2',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 2 - Inactive Admin',               1, 0, DATEADD(DAY, -150, SYSDATETIME()), NULL),
('user3',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 3 - Inactive Employee',            2, 0, DATEADD(DAY, -90, SYSDATETIME()), NULL),
('user4',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 4 - Modified Admin',               1, 1, DATEADD(DAY, -120, SYSDATETIME()), DATEADD(DAY, -5, SYSDATETIME())),
('user5',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 5 - Old Admin',                    1, 1, DATEADD(YEAR, -2, SYSDATETIME()), DATEADD(MONTH, -6, SYSDATETIME())),
('user6',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 6 - Active Employee',              2, 1, DATEADD(DAY, -100, SYSDATETIME()), NULL),
('user7',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 7 - Recently Created Employee',    2, 1, DATEADD(HOUR, -2, SYSDATETIME()), NULL),
('user8',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 8 - Modified Employee',            2, 1, DATEADD(DAY, -80, SYSDATETIME()), DATEADD(DAY, -2, SYSDATETIME())),
('user9',  '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 9 - Old Employee',                 2, 1, DATEADD(YEAR, -3, SYSDATETIME()), NULL),
('user10', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 10 - Recently Reactivated',        2, 1, DATEADD(DAY, -200, SYSDATETIME()), DATEADD(HOUR, -3, SYSDATETIME())),
('user11', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 11 - Updated Today',               2, 1, DATEADD(DAY, -30, SYSDATETIME()), SYSDATETIME()),
('user12', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 12 - Never Modified',              2, 1, DATEADD(DAY, -365, SYSDATETIME()), NULL),
('user13', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 13 - Long Time Employee',          2, 1, DATEADD(YEAR, -2, SYSDATETIME()), DATEADD(YEAR, -1, SYSDATETIME())),
('user14', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 14 - Second Active Admin',         1, 1, DATEADD(DAY, -45, SYSDATETIME()), NULL),
('user15', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 15 - Second Active Employee',      2, 1, DATEADD(DAY, -15, SYSDATETIME()), NULL),
('user16', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 16 - Newly Created Employee',      2, 1, DATEADD(HOUR, -5, SYSDATETIME()), NULL),
('user17', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 17 - Frequently Updated Employee', 2, 1, DATEADD(YEAR, -1, SYSDATETIME()), DATEADD(MINUTE, -10, SYSDATETIME())),
('user18', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 18 - Recently Modified Admin',     1, 1, DATEADD(DAY, -300, SYSDATETIME()), DATEADD(MINUTE, -30, SYSDATETIME())),
('user19', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 19 - Long Standing Employee',      2, 1, DATEADD(YEAR, -4, SYSDATETIME()), NULL),
('user20', '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em', 'User 20 - Recently Updated Employee',   2, 1, DATEADD(DAY, -60, SYSDATETIME()), DATEADD(MINUTE, -1, SYSDATETIME()));
GO






 
/* ============================================================
   INITIAL DATA
   ============================================================ */
INSERT INTO dbo.Settings (SettingsId, CompanyName, AdminAutoLockMinutes, EmployeeAutoLockMinutes, BackupTime)
VALUES (1, N'اسم الشركة', NULL, 10, '23:00');
GO

PRINT N'Real Estate Management Database created successfully.';
GO










USE RealEstateManagementDb;
GO

/* ============================================================
   SEED DATA for testing the Sales Overview screen
   - Re-runnable: every seeded row is marked with Notes = N'SEED',
     and the script deletes the old seed rows first.
   - Dates are relative to today, so overdue / upcoming always work.
   - Installment due dates are 30 days apart (deterministic results).

   Coverage:
   - 2 buildings, 8 apartments (2 unsold)
   - 6 buyers
   - Cash contract fully paid            (C1)
   - Cash contract partially paid        (C6)
   - Installments: partial down payment + partial installment + overdue   (C2)
   - Installments: down paid + paid + due TODAY (not overdue) + upcoming  (C3)
   - Installments: everything paid (completed)                            (C4)
   - Installments: nothing paid, 4 overdue                                (C5)
   - Receipts with several allocations (one receipt pays multiple items)

   EXPECTED RESULTS (all buildings) - see bottom of the file.
   ============================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRAN;

/* ---------- 0. Cleanup of previous seed ---------- */
DELETE ra
FROM dbo.ReceiptAllocations ra
JOIN dbo.Receipts r ON r.ReceiptId = ra.ReceiptId
WHERE r.Notes = N'SEED';

DELETE FROM dbo.Receipts       WHERE Notes = N'SEED';
DELETE FROM dbo.SalesContracts WHERE Notes = N'SEED';   -- installments cascade
DELETE FROM dbo.Apartments     WHERE Notes = N'SEED';
DELETE FROM dbo.People         WHERE Notes = N'SEED';
DELETE FROM dbo.Buildings      WHERE Notes = N'SEED';
DELETE FROM dbo.Users          WHERE Username = N'seed_admin';

DECLARE @T DATE = CAST(GETDATE() AS DATE);

/* ---------- 1. User ---------- */
INSERT dbo.Users (Username, PasswordHash, FullName, UserType)
VALUES (N'seed_admin', N'SEED_NOT_A_REAL_HASH', N'Seed Admin', 1);
DECLARE @U BIGINT = SCOPE_IDENTITY();

/* ---------- 2. Buildings ---------- */
INSERT dbo.Buildings (BuildingName, Address, ConstructionStatus, Notes, CreatedBy)
VALUES
    (N'عمارة النور (تجريبي)', N'شارع النصر - طنطا',  2, N'SEED', @U),
    (N'عمارة الأمل (تجريبي)', N'شارع الجلاء - طنطا', 2, N'SEED', @U);

DECLARE @B1 BIGINT = (SELECT BuildingId FROM dbo.Buildings WHERE BuildingName = N'عمارة النور (تجريبي)');
DECLARE @B2 BIGINT = (SELECT BuildingId FROM dbo.Buildings WHERE BuildingName = N'عمارة الأمل (تجريبي)');

/* ---------- 3. Apartments ---------- */
INSERT dbo.Apartments
    (BuildingId, FloorNumber, ApartmentNumber, Area, RoomsCount, BathroomsCount,
     FinishingType, ConstructionStatus, SuggestedSalePrice, Notes, CreatedBy)
VALUES
    (@B1, 1, N'101', 120.00, 3, 2, 3, 2,  500000, N'SEED', @U),
    (@B1, 1, N'102', 130.00, 3, 2, 3, 2, 1000000, N'SEED', @U),
    (@B1, 2, N'201', 125.00, 3, 2, 3, 2,  800000, N'SEED', @U),
    (@B1, 2, N'202', 110.00, 2, 1, 3, 2,  600000, N'SEED', @U),
    (@B1, 3, N'301', 140.00, 4, 2, 3, 2, 1100000, N'SEED', @U),   -- unsold
    (@B2, 1, N'101', 150.00, 3, 2, 3, 2, 1200000, N'SEED', @U),
    (@B2, 1, N'102', 135.00, 3, 2, 3, 2,  750000, N'SEED', @U),
    (@B2, 2, N'201', 120.00, 3, 2, 3, 2,  900000, N'SEED', @U);   -- unsold

DECLARE @A_B1_101 BIGINT = (SELECT ApartmentId FROM dbo.Apartments WHERE BuildingId = @B1 AND ApartmentNumber = N'101');
DECLARE @A_B1_102 BIGINT = (SELECT ApartmentId FROM dbo.Apartments WHERE BuildingId = @B1 AND ApartmentNumber = N'102');
DECLARE @A_B1_201 BIGINT = (SELECT ApartmentId FROM dbo.Apartments WHERE BuildingId = @B1 AND ApartmentNumber = N'201');
DECLARE @A_B1_202 BIGINT = (SELECT ApartmentId FROM dbo.Apartments WHERE BuildingId = @B1 AND ApartmentNumber = N'202');
DECLARE @A_B2_101 BIGINT = (SELECT ApartmentId FROM dbo.Apartments WHERE BuildingId = @B2 AND ApartmentNumber = N'101');
DECLARE @A_B2_102 BIGINT = (SELECT ApartmentId FROM dbo.Apartments WHERE BuildingId = @B2 AND ApartmentNumber = N'102');

/* ---------- 4. People (buyers) ---------- */
INSERT dbo.People (FullName, Phone, NationalId, Notes, CreatedBy)
VALUES
    (N'أحمد محمد علي',   N'01010000001', N'29901010100001', N'SEED', @U),
    (N'محمود علي حسن',   N'01010000002', N'29901010100002', N'SEED', @U),
    (N'سارة إبراهيم',    N'01010000003', N'29901010100003', N'SEED', @U),
    (N'منى خالد',        N'01010000004', N'29901010100004', N'SEED', @U),
    (N'كريم عادل',       N'01010000005', N'29901010100005', N'SEED', @U),
    (N'هدى مصطفى',       N'01010000006', N'29901010100006', N'SEED', @U);

DECLARE @P1 BIGINT = (SELECT PersonId FROM dbo.People WHERE NationalId = N'29901010100001');
DECLARE @P2 BIGINT = (SELECT PersonId FROM dbo.People WHERE NationalId = N'29901010100002');
DECLARE @P3 BIGINT = (SELECT PersonId FROM dbo.People WHERE NationalId = N'29901010100003');
DECLARE @P4 BIGINT = (SELECT PersonId FROM dbo.People WHERE NationalId = N'29901010100004');
DECLARE @P5 BIGINT = (SELECT PersonId FROM dbo.People WHERE NationalId = N'29901010100005');
DECLARE @P6 BIGINT = (SELECT PersonId FROM dbo.People WHERE NationalId = N'29901010100006');
 
    ------------------------------------------------
    -- 2. PEOPLE (SUPPLIERS)
    ------------------------------------------------

    IF NOT EXISTS (
        SELECT 1 FROM dbo.People
        WHERE Phone = '01010000001'
    )
    BEGIN
        INSERT INTO dbo.People
        (
            FullName, Phone, Address, Notes, CreatedBy
        )
        VALUES
        (
            N'شركة النور لمواد البناء',
            '01010000001',
            N'القاهرة',
            N'Seed Supplier 1',
            @CreatedBy
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.People
        WHERE Phone = '01010000002'
    )
    BEGIN
        INSERT INTO dbo.People
        (
            FullName, Phone, Address, Notes, CreatedBy
        )
        VALUES
        (
            N'مؤسسة الأمان للتوريدات',
            '01010000002',
            N'الجيزة',
            N'Seed Supplier 2',
            @CreatedBy
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.People
        WHERE Phone = '01010000003'
    )
    BEGIN
        INSERT INTO dbo.People
        (
            FullName, Phone, Address, Notes, CreatedBy
        )
        VALUES
        (
            N'شركة البناء الحديث',
            '01010000003',
            N'القليوبية',
            N'Seed Supplier 3',
            @CreatedBy
        );
    END;


    DECLARE @Supplier1 BIGINT =
        (SELECT PersonId FROM dbo.People WHERE Phone = '01010000001');

    DECLARE @Supplier2 BIGINT =
        (SELECT PersonId FROM dbo.People WHERE Phone = '01010000002');

    DECLARE @Supplier3 BIGINT =
        (SELECT PersonId FROM dbo.People WHERE Phone = '01010000003');

 



SET NOCOUNT ON;

DECLARE @CreatedBy BIGINT;

-- Get an existing user
SELECT TOP (1) @CreatedBy = UserId
FROM dbo.Users
ORDER BY UserId;

IF @CreatedBy IS NULL
    THROW 50001, 'No users found. Seed Users first.', 1;

-- Prepare buildings
DECLARE @Buildings TABLE
(
    RowNum INT PRIMARY KEY,
    BuildingId BIGINT
);

INSERT INTO @Buildings (RowNum, BuildingId)
SELECT
    ROW_NUMBER() OVER (ORDER BY BuildingId),
    BuildingId
FROM dbo.Buildings;

-- Prepare apartments with their buildings
DECLARE @Apartments TABLE
(
    RowNum INT PRIMARY KEY,
    ApartmentId BIGINT,
    BuildingId BIGINT
);

INSERT INTO @Apartments (RowNum, ApartmentId, BuildingId)
SELECT
    ROW_NUMBER() OVER (ORDER BY ApartmentId),
    ApartmentId,
    BuildingId
FROM dbo.Apartments;

-- Sample expenses
DECLARE @Expenses TABLE
(
    ExpenseDate DATE,
    Category TINYINT,
    BuildingRow INT,
    ApartmentRow INT NULL,
    Amount DECIMAL(18,2),
    Description NVARCHAR(1000)
);

INSERT INTO @Expenses
(
    ExpenseDate,
    Category,
    BuildingRow,
    ApartmentRow,
    Amount,
    Description
)
VALUES

-- General building expenses
(DATEADD(DAY, -170, CAST(GETDATE() AS DATE)), 1, 1, NULL, 3500, N'شراء مواد سباكة لإصلاح شبكة المياه بالمبنى'),
(DATEADD(DAY, -155, CAST(GETDATE() AS DATE)), 2, 1, NULL, 1200, N'فاتورة كهرباء المرافق المشتركة'),
(DATEADD(DAY, -140, CAST(GETDATE() AS DATE)), 3, 1, NULL, 2500, N'أجرة عامل نظافة وصيانة للمبنى'),
(DATEADD(DAY, -125, CAST(GETDATE() AS DATE)), 4, 1, NULL, 4800, N'أعمال إصلاح وصيانة مدخل المبنى'),
(DATEADD(DAY, -110, CAST(GETDATE() AS DATE)), 5, 1, NULL, 1800, N'شراء أدوات ومستلزمات نظافة'),
(DATEADD(DAY, -95,  CAST(GETDATE() AS DATE)), 6, 1, NULL, 2200, N'مصروفات إدارية ومصاريف تشغيل'),

-- Apartment-specific expenses
(DATEADD(DAY, -85, CAST(GETDATE() AS DATE)), 1, 1, 1, 1600, N'إصلاح تسريب مياه داخل الشقة'),
(DATEADD(DAY, -75, CAST(GETDATE() AS DATE)), 2, 1, 2, 750, N'تكلفة مستلزمات كهربائية للشقة'),
(DATEADD(DAY, -65, CAST(GETDATE() AS DATE)), 3, 1, 3, 3000, N'أجرة فني محارة وأعمال تشطيب'),
(DATEADD(DAY, -55, CAST(GETDATE() AS DATE)), 4, 1, 4, 5200, N'صيانة باب وشبابيك الشقة'),
(DATEADD(DAY, -45, CAST(GETDATE() AS DATE)), 5, 1, 5, 950, N'شراء مستلزمات تنظيف بعد انتهاء التشطيب'),
(DATEADD(DAY, -35, CAST(GETDATE() AS DATE)), 6, 1, 6, 1400, N'نقل مخلفات وأعمال نظافة للشقة'),

-- More recent expenses
(DATEADD(DAY, -25, CAST(GETDATE() AS DATE)), 1, 1, NULL, 6800, N'إصلاح جزء من شبكة الصرف الرئيسية'),
(DATEADD(DAY, -18, CAST(GETDATE() AS DATE)), 2, 1, NULL, 2100, N'فاتورة كهرباء واستهلاك المرافق'),
(DATEADD(DAY, -12, CAST(GETDATE() AS DATE)), 3, 1, 2, 1750, N'أجرة فني لإصلاح عطل داخلي'),
(DATEADD(DAY, -7,  CAST(GETDATE() AS DATE)), 4, 1, NULL, 3900, N'صيانة دهانات واجهة المبنى'),
(DATEADD(DAY, -3,  CAST(GETDATE() AS DATE)), 5, 1, 3, 600, N'شراء مستلزمات تنظيف للشقة'),
(CAST(GETDATE() AS DATE), 6, 1, NULL, 1100, N'مصاريف تشغيل وإدارة المبنى');

-- Insert expenses with valid relationships
INSERT INTO dbo.Expenses
(
    ExpenseDate,
    Category,
    BuildingId,
    ApartmentId,
    Amount,
    Description,
    CreatedBy
)
SELECT
    E.ExpenseDate,
    E.Category,

    CASE
        WHEN E.ApartmentRow IS NOT NULL
            THEN A.BuildingId
        ELSE B.BuildingId
    END,

    A.ApartmentId,
    E.Amount,
    E.Description,
    @CreatedBy

FROM @Expenses E

LEFT JOIN @Buildings B
    ON B.RowNum = E.BuildingRow

LEFT JOIN @Apartments A
    ON A.RowNum = E.ApartmentRow

WHERE
    (
        E.ApartmentRow IS NOT NULL
        AND A.ApartmentId IS NOT NULL
    )
    OR
    (
        E.ApartmentRow IS NULL
        AND B.BuildingId IS NOT NULL
    );

PRINT 'Expenses seed data inserted successfully.';














USE [RealEstateManagementDb];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    ---------------------------------------------------------
    -- 1. GET EXISTING USER
    ---------------------------------------------------------

    DECLARE @CreatedBy BIGINT;

    SELECT @CreatedBy = MIN(UserId)
    FROM dbo.Users;

    IF @CreatedBy IS NULL
        THROW 50001, 'No users found. Create a user first.', 1;


    ---------------------------------------------------------
    -- 2. SUPPLIERS (PEOPLE)
    ---------------------------------------------------------

    DECLARE @Suppliers TABLE
    (
        Phone NVARCHAR(30),
        FullName NVARCHAR(200)
    );

    INSERT INTO @Suppliers VALUES
    (N'01010000001', N'شركة النور لتجارة مواد البناء'),
    (N'01010000002', N'مؤسسة الحديد المصري'),
    (N'01010000003', N'شركة الأمل للتوريدات'),
    (N'01010000004', N'مؤسسة الإعمار لمواد البناء'),
    (N'01010000005', N'شركة المستقبل للتجارة');

    INSERT INTO dbo.People
    (
        FullName,
        Phone,
        Address,
        Notes,
        CreatedBy
    )
    SELECT
        S.FullName,
        S.Phone,
        N'مصر - محافظة الغربية',
        N'Seed supplier data',
        @CreatedBy
    FROM @Suppliers S
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.People P
        WHERE P.Phone = S.Phone
    );


    ---------------------------------------------------------
    -- 3. ITEMS
    ---------------------------------------------------------

    DECLARE @Items TABLE
    (
        ItemName NVARCHAR(200),
        Category TINYINT,
        Unit TINYINT,
        MinimumStock DECIMAL(18,3)
    );

    INSERT INTO @Items VALUES
    (N'أسمنت السويس', 1, 2, 50),
    (N'حديد عز 12 مم', 2, 3, 2),
    (N'طوب أحمر', 3, 1, 1000),
    (N'رمل ناعم', 3, 7, 10),
    (N'مواسير PVC 4 بوصة', 4, 5, 20),
    (N'وصلات سباكة', 4, 1, 50),
    (N'كابل كهرباء 4 مم', 5, 9, 5),
    (N'قاطع كهرباء 32 أمبير', 5, 1, 10),
    (N'سيراميك أرضيات', 6, 6, 20),
    (N'لاصق سيراميك', 6, 2, 20),
    (N'دهان بلاستيك أبيض', 7, 9, 10),
    (N'فرشاة دهان', 7, 1, 10),
    (N'باب خشب', 8, 1, 2),
    (N'مسامير', 8, 4, 5),
    (N'عازل مائي', 9, 9, 5);

    INSERT INTO dbo.Items
    (
        ItemName,
        Category,
        Unit,
        MinimumStock,
        CreatedBy
    )
    SELECT
        I.ItemName,
        I.Category,
        I.Unit,
        I.MinimumStock,
        @CreatedBy
    FROM @Items I
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Items Existing
        WHERE Existing.ItemName = I.ItemName
    );


    ---------------------------------------------------------
    -- 4. PURCHASE INVOICES
    ---------------------------------------------------------

    DECLARE @Invoices TABLE
    (
        Phone NVARCHAR(30),
        InvoiceNumber NVARCHAR(100),
        InvoiceDate DATE,
        DiscountAmount DECIMAL(18,2),
        AdditionalCosts DECIMAL(18,2),
        Notes NVARCHAR(1000)
    );

    INSERT INTO @Invoices VALUES

    -- Supplier 1
    (N'01010000001', N'SUP-1001', '2026-11-01', 0, 0,
        N'شراء أسمنت وحديد'),

    (N'01010000001', N'SUP-1002', '2026-11-10', 1000, 500,
        N'شراء طوب ورمل'),

    -- Supplier 2
    (N'01010000002', N'SUP-2001', '2026-11-03', 0, 0,
        N'شراء مستلزمات سباكة'),

    (N'01010000002', N'SUP-2002', '2026-11-15', 0, 0,
        N'شراء مستلزمات كهرباء'), 

    (N'01010000003', N'SUP-3002', '2026-11-20', 375, 0,
        N'شراء دهانات'),

    -- Supplier 4
    (N'01010000004', N'SUP-4001', '2026-11-08', 0, 0,
        N'شراء أخشاب ومسامير'),

    -- Supplier 5
    (N'01010000005', N'SUP-5001', '2026-11-25', 0, 500,
        N'شراء مواد عزل ورمل');


    INSERT INTO dbo.PurchaseInvoices
    (
        InvoiceDate,
        PersonId,
        SupplierInvoiceNumber,
        DiscountAmount,
        AdditionalCosts,
        Notes,
        CreatedBy
    )
    SELECT
        I.InvoiceDate,
        P.PersonId,
        I.InvoiceNumber,
        I.DiscountAmount,
        I.AdditionalCosts,
        I.Notes,
        @CreatedBy
    FROM @Invoices I
    INNER JOIN dbo.People P
        ON P.Phone = I.Phone
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.PurchaseInvoices Existing
        WHERE Existing.PersonId = P.PersonId
          AND Existing.SupplierInvoiceNumber = I.InvoiceNumber
    );


    ---------------------------------------------------------
    -- 5. PURCHASE INVOICE ITEMS
    ---------------------------------------------------------

    DECLARE @InvoiceItems TABLE
    (
        InvoiceNumber NVARCHAR(100),
        ItemName NVARCHAR(200),
        Quantity DECIMAL(18,3),
        UnitCost DECIMAL(18,4),
        DiscountAmount DECIMAL(18,2)
    );

    INSERT INTO @InvoiceItems VALUES

    -- SUP-1001 = 109,000
    (N'SUP-1001', N'أسمنت السويس', 100, 250, 0),
    (N'SUP-1001', N'حديد عز 12 مم', 2, 42000, 0),

    -- SUP-1002 = 48,500 after header adjustments
    (N'SUP-1002', N'طوب أحمر', 5000, 8, 0),
    (N'SUP-1002', N'رمل ناعم', 20, 450, 0),

    -- SUP-2001 = 13,200
    (N'SUP-2001', N'مواسير PVC 4 بوصة', 120, 85, 0),
    (N'SUP-2001', N'وصلات سباكة', 200, 15, 0),

    -- SUP-2002 = 23,000
    (N'SUP-2002', N'كابل كهرباء 4 مم', 10, 1800, 0),
    (N'SUP-2002', N'قاطع كهرباء 32 أمبير', 20, 250, 0),
 

    -- SUP-3002 = 20,000 after header discount
    (N'SUP-3002', N'دهان بلاستيك أبيض', 30, 650, 0),
    (N'SUP-3002', N'فرشاة دهان', 25, 35, 0),

    -- SUP-4001 = 31,000
    (N'SUP-4001', N'باب خشب', 8, 3500, 0),
    (N'SUP-4001', N'مسامير', 50, 60, 0),

    -- SUP-5001 = 14,000 including additional costs
    (N'SUP-5001', N'عازل مائي', 10, 900, 0),
    (N'SUP-5001', N'رمل ناعم', 10, 450, 0);


    INSERT INTO dbo.PurchaseInvoiceItems
    (
        PurchaseInvoiceId,
        ItemId,
        Quantity,
        UnitCost,
        DiscountAmount
    )
    SELECT
        PI.PurchaseInvoiceId,
        It.ItemId,
        II.Quantity,
        II.UnitCost,
        II.DiscountAmount
    FROM @InvoiceItems II
    INNER JOIN dbo.PurchaseInvoices PI
        ON PI.SupplierInvoiceNumber = II.InvoiceNumber
    INNER JOIN dbo.Items It
        ON It.ItemName = II.ItemName
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.PurchaseInvoiceItems Existing
        WHERE Existing.PurchaseInvoiceId = PI.PurchaseInvoiceId
          AND Existing.ItemId = It.ItemId
    );


    ---------------------------------------------------------
    -- 6. SUPPLIER PAYMENTS
    ---------------------------------------------------------

    DECLARE @Payments TABLE
    (
        Phone NVARCHAR(30),
        PaymentDate DATE,
        Notes NVARCHAR(1000)
    );

    INSERT INTO @Payments VALUES

    (N'01010000001', '2026-11-12', N'SEED-PAY-1001'),
    (N'01010000001', '2026-11-13', N'SEED-PAY-1002'),
    (N'01010000002', '2026-11-16', N'SEED-PAY-2002'), 
    (N'01010000004', '2026-11-25', N'SEED-PAY-4001');


    INSERT INTO dbo.SupplierPayments
    (
        PaymentDate,
        PersonId,
        Notes,
        CreatedBy
    )
    SELECT
        Pmt.PaymentDate,
        P.PersonId,
        Pmt.Notes,
        @CreatedBy
    FROM @Payments Pmt
    INNER JOIN dbo.People P
        ON P.Phone = Pmt.Phone
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.SupplierPayments Existing
        WHERE Existing.PersonId = P.PersonId
          AND Existing.Notes = Pmt.Notes
    );


    ---------------------------------------------------------
    -- 7. SUPPLIER PAYMENT ALLOCATIONS
    ---------------------------------------------------------

    DECLARE @Allocations TABLE
    (
        PaymentNotes NVARCHAR(1000),
        InvoiceNumber NVARCHAR(100),
        Amount DECIMAL(18,2)
    );

    INSERT INTO @Allocations VALUES

    -- Full paid: SUP-1001 = 109,000
    (N'SEED-PAY-1001', N'SUP-1001', 109000),

    -- Partial paid: SUP-1002 = 48,500
    (N'SEED-PAY-1002', N'SUP-1002', 15000),

    -- Partial paid: SUP-2002 = 23,000
    (N'SEED-PAY-2002', N'SUP-2002', 5000),
 

    -- Partial paid: SUP-4001 = 31,000
    (N'SEED-PAY-4001', N'SUP-4001', 10000);


    INSERT INTO dbo.SupplierPaymentAllocations
    (
        SupplierPaymentId,
        PurchaseInvoiceId,
        Amount
    )
    SELECT
        SP.SupplierPaymentId,
        PI.PurchaseInvoiceId,
        A.Amount
    FROM @Allocations A
    INNER JOIN dbo.SupplierPayments SP
        ON SP.Notes = A.PaymentNotes
    INNER JOIN dbo.PurchaseInvoices PI
        ON PI.SupplierInvoiceNumber = A.InvoiceNumber
    INNER JOIN dbo.People P
        ON P.PersonId = PI.PersonId
       AND P.PersonId = SP.PersonId
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.SupplierPaymentAllocations Existing
        WHERE Existing.SupplierPaymentId = SP.SupplierPaymentId
          AND Existing.PurchaseInvoiceId = PI.PurchaseInvoiceId
    );


    COMMIT TRANSACTION;

    PRINT 'Seed data inserted successfully.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO
