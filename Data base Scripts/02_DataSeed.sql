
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


    ------------------------------------------------
    -- 3. ITEMS
    ------------------------------------------------

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Items
        WHERE ItemName = N'أسمنت السويس'
    )
    BEGIN
        INSERT INTO dbo.Items
        (
            ItemName, Category, Unit,
            MinimumStock, Notes, CreatedBy
        )
        VALUES
        (
            N'أسمنت السويس', 1, 2,
            50, N'Seed Item', @CreatedBy
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Items
        WHERE ItemName = N'حديد تسليح'
    )
    BEGIN
        INSERT INTO dbo.Items
        (
            ItemName, Category, Unit,
            MinimumStock, Notes, CreatedBy
        )
        VALUES
        (
            N'حديد تسليح', 2, 3,
            1, N'Seed Item', @CreatedBy
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Items
        WHERE ItemName = N'طوب أحمر'
    )
    BEGIN
        INSERT INTO dbo.Items
        (
            ItemName, Category, Unit,
            MinimumStock, Notes, CreatedBy
        )
        VALUES
        (
            N'طوب أحمر', 3, 1,
            1000, N'Seed Item', @CreatedBy
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Items
        WHERE ItemName = N'رمل'
    )
    BEGIN
        INSERT INTO dbo.Items
        (
            ItemName, Category, Unit,
            MinimumStock, Notes, CreatedBy
        )
        VALUES
        (
            N'رمل', 3, 7,
            5, N'Seed Item', @CreatedBy
        );
    END;


    DECLARE @Cement BIGINT =
        (SELECT ItemId FROM dbo.Items WHERE ItemName = N'أسمنت السويس');

    DECLARE @Steel BIGINT =
        (SELECT ItemId FROM dbo.Items WHERE ItemName = N'حديد تسليح');

    DECLARE @Bricks BIGINT =
        (SELECT ItemId FROM dbo.Items WHERE ItemName = N'طوب أحمر');

    DECLARE @Sand BIGINT =
        (SELECT ItemId FROM dbo.Items WHERE ItemName = N'رمل');


    ------------------------------------------------
    -- 4. PURCHASE INVOICES
    ------------------------------------------------

    -- Invoice 1: Fully Paid
    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoices
        WHERE PersonId = @Supplier1
          AND SupplierInvoiceNumber = 'SEED-P-001'
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoices
        (
            InvoiceDate, PersonId,
            SupplierInvoiceNumber,
            AdditionalCosts, CreatedBy
        )
        VALUES
        (
            DATEADD(DAY, -30, CONVERT(DATE, GETDATE())),
            @Supplier1, 'SEED-P-001',
            500, @CreatedBy
        );
    END;


    -- Invoice 2: Partially Paid
    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoices
        WHERE PersonId = @Supplier1
          AND SupplierInvoiceNumber = 'SEED-P-002'
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoices
        (
            InvoiceDate, PersonId,
            SupplierInvoiceNumber, CreatedBy
        )
        VALUES
        (
            DATEADD(DAY, -20, CONVERT(DATE, GETDATE())),
            @Supplier1, 'SEED-P-002',
            @CreatedBy
        );
    END;


    -- Invoice 3: Completely Unpaid
    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoices
        WHERE PersonId = @Supplier2
          AND SupplierInvoiceNumber = 'SEED-P-003'
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoices
        (
            InvoiceDate, PersonId,
            SupplierInvoiceNumber, CreatedBy
        )
        VALUES
        (
            DATEADD(DAY, -15, CONVERT(DATE, GETDATE())),
            @Supplier2, 'SEED-P-003',
            @CreatedBy
        );
    END;


    -- Invoice 4: Partially Paid
    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoices
        WHERE PersonId = @Supplier2
          AND SupplierInvoiceNumber = 'SEED-P-004'
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoices
        (
            InvoiceDate, PersonId,
            SupplierInvoiceNumber, CreatedBy
        )
        VALUES
        (
            DATEADD(DAY, -10, CONVERT(DATE, GETDATE())),
            @Supplier2, 'SEED-P-004',
            @CreatedBy
        );
    END;


    -- Invoice 5: Completely Unpaid
    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoices
        WHERE PersonId = @Supplier3
          AND SupplierInvoiceNumber = 'SEED-P-005'
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoices
        (
            InvoiceDate, PersonId,
            SupplierInvoiceNumber, CreatedBy
        )
        VALUES
        (
            DATEADD(DAY, -5, CONVERT(DATE, GETDATE())),
            @Supplier3, 'SEED-P-005',
            @CreatedBy
        );
    END;


    ------------------------------------------------
    -- 5. GET INVOICE IDS
    ------------------------------------------------

    DECLARE @Invoice1 BIGINT, @Invoice2 BIGINT,
            @Invoice3 BIGINT, @Invoice4 BIGINT,
            @Invoice5 BIGINT;

    SELECT @Invoice1 = PurchaseInvoiceId
    FROM dbo.PurchaseInvoices
    WHERE PersonId = @Supplier1
      AND SupplierInvoiceNumber = 'SEED-P-001';

    SELECT @Invoice2 = PurchaseInvoiceId
    FROM dbo.PurchaseInvoices
    WHERE PersonId = @Supplier1
      AND SupplierInvoiceNumber = 'SEED-P-002';

    SELECT @Invoice3 = PurchaseInvoiceId
    FROM dbo.PurchaseInvoices
    WHERE PersonId = @Supplier2
      AND SupplierInvoiceNumber = 'SEED-P-003';

    SELECT @Invoice4 = PurchaseInvoiceId
    FROM dbo.PurchaseInvoices
    WHERE PersonId = @Supplier2
      AND SupplierInvoiceNumber = 'SEED-P-004';

    SELECT @Invoice5 = PurchaseInvoiceId
    FROM dbo.PurchaseInvoices
    WHERE PersonId = @Supplier3
      AND SupplierInvoiceNumber = 'SEED-P-005';


    ------------------------------------------------
    -- 6. PURCHASE INVOICE ITEMS
    ------------------------------------------------

    -- Invoice 1: 100 Cement = 25,000 + 500 costs = 25,500

    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoiceItems
        WHERE PurchaseInvoiceId = @Invoice1 AND ItemId = @Cement
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoiceItems
        (PurchaseInvoiceId, ItemId, Quantity, UnitCost)
        VALUES
        (@Invoice1, @Cement, 100, 250);
    END;


    -- Invoice 2: 1 Ton Steel = 30,000

    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoiceItems
        WHERE PurchaseInvoiceId = @Invoice2 AND ItemId = @Steel
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoiceItems
        (PurchaseInvoiceId, ItemId, Quantity, UnitCost)
        VALUES
        (@Invoice2, @Steel, 1, 30000);
    END;


    -- Invoice 3: 5,000 Bricks = 40,000

    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoiceItems
        WHERE PurchaseInvoiceId = @Invoice3 AND ItemId = @Bricks
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoiceItems
        (PurchaseInvoiceId, ItemId, Quantity, UnitCost)
        VALUES
        (@Invoice3, @Bricks, 5000, 8);
    END;


    -- Invoice 4: 20 Cubic Meters Sand = 24,000

    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoiceItems
        WHERE PurchaseInvoiceId = @Invoice4 AND ItemId = @Sand
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoiceItems
        (PurchaseInvoiceId, ItemId, Quantity, UnitCost)
        VALUES
        (@Invoice4, @Sand, 20, 1200);
    END;


    -- Invoice 5: 40 Cement = 10,000

    IF NOT EXISTS (
        SELECT 1 FROM dbo.PurchaseInvoiceItems
        WHERE PurchaseInvoiceId = @Invoice5 AND ItemId = @Cement
    )
    BEGIN
        INSERT INTO dbo.PurchaseInvoiceItems
        (PurchaseInvoiceId, ItemId, Quantity, UnitCost)
        VALUES
        (@Invoice5, @Cement, 40, 250);
    END;


    ------------------------------------------------
    -- 7. SUPPLIER PAYMENTS
    ------------------------------------------------

    -- Payment 1: Supplier 1
    -- Allocated: 25,500 + 10,000 = 35,500

    IF NOT EXISTS (
        SELECT 1 FROM dbo.SupplierPayments
        WHERE PersonId = @Supplier1
          AND Notes = N'SEED-PAYMENT-001'
    )
    BEGIN
        INSERT INTO dbo.SupplierPayments
        (
            PaymentDate, PersonId, Notes, CreatedBy
        )
        VALUES
        (
            CONVERT(DATE, GETDATE()),
            @Supplier1,
            N'SEED-PAYMENT-001',
            @CreatedBy
        );
    END;


    -- Payment 2: Supplier 2
    -- Allocated: 6,000

    IF NOT EXISTS (
        SELECT 1 FROM dbo.SupplierPayments
        WHERE PersonId = @Supplier2
          AND Notes = N'SEED-PAYMENT-002'
    )
    BEGIN
        INSERT INTO dbo.SupplierPayments
        (
            PaymentDate, PersonId, Notes, CreatedBy
        )
        VALUES
        (
            CONVERT(DATE, GETDATE()),
            @Supplier2,
            N'SEED-PAYMENT-002',
            @CreatedBy
        );
    END;


    DECLARE @Payment1 BIGINT, @Payment2 BIGINT;

    SELECT @Payment1 = SupplierPaymentId
    FROM dbo.SupplierPayments
    WHERE PersonId = @Supplier1
      AND Notes = N'SEED-PAYMENT-001';

    SELECT @Payment2 = SupplierPaymentId
    FROM dbo.SupplierPayments
    WHERE PersonId = @Supplier2
      AND Notes = N'SEED-PAYMENT-002';


    ------------------------------------------------
    -- 8. SUPPLIER PAYMENT ALLOCATIONS
    ------------------------------------------------

    -- Fully pay Invoice 1

    IF NOT EXISTS (
        SELECT 1 FROM dbo.SupplierPaymentAllocations
        WHERE SupplierPaymentId = @Payment1
          AND PurchaseInvoiceId = @Invoice1
    )
    BEGIN
        INSERT INTO dbo.SupplierPaymentAllocations
        (SupplierPaymentId, PurchaseInvoiceId, Amount)
        VALUES
        (@Payment1, @Invoice1, 25500);
    END;


    -- Partially pay Invoice 2

    IF NOT EXISTS (
        SELECT 1 FROM dbo.SupplierPaymentAllocations
        WHERE SupplierPaymentId = @Payment1
          AND PurchaseInvoiceId = @Invoice2
    )
    BEGIN
        INSERT INTO dbo.SupplierPaymentAllocations
        (SupplierPaymentId, PurchaseInvoiceId, Amount)
        VALUES
        (@Payment1, @Invoice2, 10000);
    END;


    -- Partially pay Invoice 4

    IF NOT EXISTS (
        SELECT 1 FROM dbo.SupplierPaymentAllocations
        WHERE SupplierPaymentId = @Payment2
          AND PurchaseInvoiceId = @Invoice4
    )
    BEGIN
        INSERT INTO dbo.SupplierPaymentAllocations
        (SupplierPaymentId, PurchaseInvoiceId, Amount)
        VALUES
        (@Payment2, @Invoice4, 6000);
    END;


    COMMIT TRANSACTION;

    PRINT 'Purchases seed data inserted successfully.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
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
-- seed_admin is kept on purpose (other seed scripts reference it)

DECLARE @T DATE = CAST(GETDATE() AS DATE);

/* ---------- 1. User ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'seed_admin')
    INSERT dbo.Users (Username, PasswordHash, FullName, UserType)
    VALUES (N'seed_admin', N'SEED_NOT_A_REAL_HASH', N'Seed Admin', 1);
DECLARE @U BIGINT = (SELECT UserId FROM dbo.Users WHERE Username = N'seed_admin');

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
   







USE RealEstateManagementDb;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @T DATE = CONVERT(DATE, GETDATE());
    DECLARE @CreatedBy BIGINT;

    SELECT TOP (1)
        @CreatedBy = UserId
    FROM dbo.Users
    WHERE IsActive = 1
    ORDER BY UserId;

    IF @CreatedBy IS NULL
        THROW 50001, 'No active user found.', 1;
 

    /* ========================================================
       2. GET EXISTING APARTMENTS
       ======================================================== */

    DECLARE @A1 BIGINT, @A2 BIGINT;

    SELECT @A1 = a.ApartmentId
    FROM dbo.Apartments a
    JOIN dbo.Buildings b ON b.BuildingId = a.BuildingId
    WHERE b.BuildingName = N'عمارة النور (تجريبي)'
      AND a.ApartmentNumber = N'301';

    SELECT @A2 = a.ApartmentId
    FROM dbo.Apartments a
    JOIN dbo.Buildings b ON b.BuildingId = a.BuildingId
    WHERE b.BuildingName = N'عمارة الأمل (تجريبي)'
      AND a.ApartmentNumber = N'201';

    IF @A1 IS NULL OR @A2 IS NULL
        THROW 50002, 'Required seed apartments were not found.', 1;


    /* ========================================================
       3. TENANTS
       ======================================================== */

    INSERT INTO dbo.People
    (
        FullName, Phone, Address, Notes, CreatedBy
    )
    VALUES
    (
        N'يوسف أحمد - مستأجر تجريبي',
        N'01120000001',
        N'طنطا',
        N'SEED-RENTAL-TENANT-001',
        @CreatedBy
    ),
    (
        N'عمر محمود - مستأجر تجريبي',
        N'01120000002',
        N'طنطا',
        N'SEED-RENTAL-TENANT-002',
        @CreatedBy
    );

    DECLARE @P1 BIGINT =
    (
        SELECT PersonId FROM dbo.People
        WHERE Phone = N'01120000001'
    );

    DECLARE @P2 BIGINT =
    (
        SELECT PersonId FROM dbo.People
        WHERE Phone = N'01120000002'
    );

 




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
