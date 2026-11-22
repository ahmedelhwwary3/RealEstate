/* ============================================================
   REAL ESTATE MANAGEMENT SYSTEM - FINAL SCHEMA (SQL Server)

   Design rules:
   - One owner; buildings -> apartments.
   - Balances are never stored; they are computed in Views.
   - Hard delete for documents (contracts, receipts, invoices...).
   - IsActive (deactivate) for entities referenced by documents:
     People, Buildings, Apartments, Items.
   - Roles (buyer / tenant / supplier) come from relationships, not a column.
   - Enums are stored as TINYINT; the C# enum is the source of truth.

   ------------------------------------------------------------
   ENUM VALUES
   ------------------------------------------------------------
   UserType                    1 Admin | 2 Employee
   BuildingConstructionStatus  1 UnderConstruction | 2 Completed | 3 Stopped
   ApartmentConstructionStatus 1 UnderConstruction | 2 Completed | 3 NeedsMaintenance
   FinishingType (nullable)    1 RedBrick | 2 HalfFinished | 3 FullyFinished | 4 Luxury
   BlockStatus  [Flags]        0 None | 1 Sale | 2 Rent | 4 Owner   (valid 0..7)
   PaymentType (sale)          1 Cash | 2 Installments
   ReceiptAllocationType       1 SaleDownPayment | 2 SaleInstallment
                               3 RentalInstallment | 4 RentalDeposit
   ItemCategory                1 CementAndConcrete | 2 Steel | 3 BricksAndSand
                               4 Plumbing | 5 Electrical | 6 Tiles | 7 Paint
                               8 Carpentry | 9 Other
   ItemUnit                    1 Piece | 2 Bag | 3 Ton | 4 Kg | 5 Meter
                               6 SquareMeter | 7 CubicMeter | 8 Liter
                               9 Box | 10 Other
   ExpenseCategory             1 Salaries | 2 ElectricityWater | 3 Maintenance
                               4 Transport | 5 GovernmentFees | 6 Other

   Computed (in Views only, NOT stored):
   RentalContractStatus        1 Active | 2 Expired | 3 TerminatedEarly
   ApartmentAvailability       1 Available | 2 Rented | 3 Sold | 4 SoldAndRented

   ------------------------------------------------------------
   DELETE ORDER (enforced by the Service layer, in one transaction)
   ------------------------------------------------------------
   Delete SalesContract  : its ReceiptAllocations (down payment + installments)
                           -> SaleInstallments -> SalesContract -> empty Receipts
   Delete RentalContract : its ReceiptAllocations (installments + deposit)
                           -> RentalInstallments -> RentalContract -> empty Receipts
   Delete PurchaseInvoice: its SupplierPaymentAllocations -> invoice (items cascade)
                           -> empty SupplierPayments
                           (block if it would make stock negative)
   Delete Receipt        : allocations cascade
   Delete SupplierPayment: allocations cascade
   ============================================================ */

USE master;
GO

IF DB_ID(N'RealEstateManagementDb') IS NULL
    CREATE DATABASE RealEstateManagementDb;
GO

USE RealEstateManagementDb;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO


/* ============================================================
   1. USERS
   ============================================================ */
CREATE TABLE dbo.Users
(
    UserId        BIGINT IDENTITY(1,1) NOT NULL,
    Username      NVARCHAR(50)  NOT NULL,
    PasswordHash  NVARCHAR(500) NOT NULL,
    FullName      NVARCHAR(150) NOT NULL,
    UserType      TINYINT NOT NULL,              -- 1 Admin, 2 Employee
    IsActive      BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedAt     DATETIME2(0) NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),
    ModifiedAt    DATETIME2(0) NULL,
    RowVersion    ROWVERSION NOT NULL,

    CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT CK_Users_UserType CHECK (UserType IN (1,2)),
    CONSTRAINT CK_Users_Username CHECK (LEN(LTRIM(RTRIM(Username))) > 0),
    CONSTRAINT CK_Users_FullName CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),
    CONSTRAINT CK_Users_PasswordHash CHECK (LEN(PasswordHash) > 0)
);
GO


/* ============================================================
   2. SETTINGS  (company info + system settings, single row)
   ============================================================ */
CREATE TABLE dbo.Settings
(
    SettingsId              INT NOT NULL CONSTRAINT DF_Settings_Id DEFAULT (1),

    -- Company
    CompanyName             NVARCHAR(200) NOT NULL,
    Address                 NVARCHAR(500) NULL,
    MainPhone               NVARCHAR(30)  NULL,
    SecondaryPhone          NVARCHAR(30)  NULL,
    LogoPath                NVARCHAR(500) NULL,

    -- System
    AdminAutoLockMinutes    SMALLINT NULL,
    EmployeeAutoLockMinutes SMALLINT NULL,
    BackupTime              TIME(0) NOT NULL CONSTRAINT DF_Settings_BackupTime DEFAULT ('23:00'),

    ModifiedAt              DATETIME2(0) NOT NULL CONSTRAINT DF_Settings_ModifiedAt DEFAULT (SYSDATETIME()),
    ModifiedBy              BIGINT NULL,
    RowVersion              ROWVERSION NOT NULL,

    CONSTRAINT PK_Settings PRIMARY KEY CLUSTERED (SettingsId),
    CONSTRAINT FK_Settings_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Settings_SingleRow CHECK (SettingsId = 1),
    CONSTRAINT CK_Settings_CompanyName CHECK (LEN(LTRIM(RTRIM(CompanyName))) > 0),
    CONSTRAINT CK_Settings_AdminLock CHECK (AdminAutoLockMinutes IS NULL OR AdminAutoLockMinutes > 0),
    CONSTRAINT CK_Settings_EmployeeLock CHECK (EmployeeAutoLockMinutes IS NULL OR EmployeeAutoLockMinutes > 0)
);
GO


/* ============================================================
   3. BUILDINGS
   ============================================================ */
CREATE TABLE dbo.Buildings
(
    BuildingId         BIGINT IDENTITY(1,1) NOT NULL,
    BuildingName       NVARCHAR(150) NOT NULL,
    Address            NVARCHAR(500) NULL,
    ConstructionStatus TINYINT NOT NULL,         -- 1 UnderConstruction, 2 Completed, 3 Stopped
    Notes              NVARCHAR(1000) NULL,
    IsActive           BIT NOT NULL CONSTRAINT DF_Buildings_IsActive DEFAULT (1),

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_Buildings_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Buildings PRIMARY KEY CLUSTERED (BuildingId),
    CONSTRAINT UQ_Buildings_Name UNIQUE (BuildingName),
    CONSTRAINT FK_Buildings_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Buildings_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Buildings_ConstructionStatus CHECK (ConstructionStatus IN (1,2,3)),
    CONSTRAINT CK_Buildings_Name CHECK (LEN(LTRIM(RTRIM(BuildingName))) > 0)
);
GO


/* ============================================================
   4. APARTMENTS
   Floor is a number (0 = ground). Availability (available / sold /
   rented) is computed in vw_ApartmentStatus.
   ============================================================ */
CREATE TABLE dbo.Apartments
(
    ApartmentId     BIGINT IDENTITY(1,1) NOT NULL,
    BuildingId      BIGINT NOT NULL,
    FloorNumber     INT NOT NULL,                -- 0 = ground floor
    ApartmentNumber NVARCHAR(30) NOT NULL,

    Area            DECIMAL(10,2) NOT NULL,
    RoomsCount      TINYINT NOT NULL,
    BathroomsCount  TINYINT NOT NULL,

    FinishingType      TINYINT NULL,             -- 1 RedBrick, 2 HalfFinished, 3 FullyFinished, 4 Luxury
    ConstructionStatus TINYINT NOT NULL,         -- 1 UnderConstruction, 2 Completed, 3 NeedsMaintenance

    SuggestedSalePrice DECIMAL(18,2) NULL,
    SuggestedRentPrice DECIMAL(18,2) NULL,

    BlockStatus TINYINT NOT NULL CONSTRAINT DF_Apartments_BlockStatus DEFAULT (0), -- Flags: 1 Sale, 2 Rent, 4 Owner
    BlockReason NVARCHAR(500) NULL,

    Notes    NVARCHAR(1000) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Apartments_IsActive DEFAULT (1),

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_Apartments_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Apartments PRIMARY KEY CLUSTERED (ApartmentId),
    CONSTRAINT UQ_Apartments_Building_Number UNIQUE (BuildingId, ApartmentNumber),
    -- Needed so Expenses / MaterialIssues can verify apartment belongs to the building
    CONSTRAINT UQ_Apartments_Id_Building UNIQUE (ApartmentId, BuildingId),

    CONSTRAINT FK_Apartments_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(BuildingId),
    CONSTRAINT FK_Apartments_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Apartments_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_Apartments_Number CHECK (LEN(LTRIM(RTRIM(ApartmentNumber))) > 0),
    CONSTRAINT CK_Apartments_Area CHECK (Area > 0),
    CONSTRAINT CK_Apartments_Rooms CHECK (RoomsCount >= 0 AND BathroomsCount >= 0),
    CONSTRAINT CK_Apartments_Finishing CHECK (FinishingType IS NULL OR FinishingType BETWEEN 1 AND 4),
    CONSTRAINT CK_Apartments_ConstructionStatus CHECK (ConstructionStatus IN (1,2,3)),
    CONSTRAINT CK_Apartments_SalePrice CHECK (SuggestedSalePrice IS NULL OR SuggestedSalePrice >= 0),
    CONSTRAINT CK_Apartments_RentPrice CHECK (SuggestedRentPrice IS NULL OR SuggestedRentPrice >= 0),
    CONSTRAINT CK_Apartments_BlockStatus CHECK (BlockStatus BETWEEN 0 AND 7),
    CONSTRAINT CK_Apartments_BlockReason CHECK
    (
        BlockStatus = 0
        OR (BlockReason IS NOT NULL AND LEN(LTRIM(RTRIM(BlockReason))) > 0)
    )
);
GO


/* ============================================================
   5. PEOPLE  (buyers, tenants, suppliers - role from relationships)
   ============================================================ */
CREATE TABLE dbo.People
(
    PersonId       BIGINT IDENTITY(1,1) NOT NULL,
    FullName       NVARCHAR(200) NOT NULL,
    Phone          NVARCHAR(30)  NOT NULL,
    AlternatePhone NVARCHAR(30)  NULL,
    NationalId     NVARCHAR(30)  NULL,
    TaxNumber      NVARCHAR(50)  NULL,
    Address        NVARCHAR(500) NULL,
    Notes          NVARCHAR(1000) NULL,
    IsActive       BIT NOT NULL CONSTRAINT DF_People_IsActive DEFAULT (1),

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_People_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_People PRIMARY KEY CLUSTERED (PersonId),
    CONSTRAINT FK_People_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_People_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_People_Name CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),
    CONSTRAINT CK_People_Phone CHECK (LEN(LTRIM(RTRIM(Phone))) > 0),
    CONSTRAINT CK_People_NationalId CHECK (NationalId IS NULL OR LEN(LTRIM(RTRIM(NationalId))) > 0)
);
GO

-- Prevent duplicate national IDs (NULLs ignored)
CREATE UNIQUE INDEX UX_People_NationalId
ON dbo.People(NationalId)
WHERE NationalId IS NOT NULL;
GO

CREATE INDEX IX_People_FullName ON dbo.People(FullName);
GO
CREATE INDEX IX_People_Phone ON dbo.People(Phone);
GO


/* ============================================================
   6. SALES CONTRACTS
   One contract per apartment (hard delete = cancellation).
   ============================================================ */
CREATE TABLE dbo.SalesContracts
(
    SalesContractId BIGINT IDENTITY(1,1) NOT NULL,
    ContractDate    DATE NOT NULL CONSTRAINT DF_SalesContracts_Date DEFAULT (CONVERT(DATE, SYSDATETIME())),

    ApartmentId BIGINT NOT NULL,
    PersonId    BIGINT NOT NULL,                 -- buyer

    PaymentType TINYINT NOT NULL,                -- 1 Cash, 2 Installments
    ContractPrice DECIMAL(18,2) NOT NULL,
    DownPayment   DECIMAL(18,2) NOT NULL,

    InstallmentCount          INT NULL,
    InstallmentIntervalMonths INT NULL,
    FirstDueDate              DATE NULL,

    ExpectedHandoverDate DATE NULL,
    AreaAtContract DECIMAL(10,2) NOT NULL,       -- frozen: apartment area at contract time

    Notes NVARCHAR(1000) NULL,

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_SalesContracts_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_SalesContracts PRIMARY KEY CLUSTERED (SalesContractId),
    CONSTRAINT UQ_SalesContracts_Apartment UNIQUE (ApartmentId),

    CONSTRAINT FK_SalesContracts_Apartments FOREIGN KEY (ApartmentId) REFERENCES dbo.Apartments(ApartmentId),
    CONSTRAINT FK_SalesContracts_People FOREIGN KEY (PersonId) REFERENCES dbo.People(PersonId),
    CONSTRAINT FK_SalesContracts_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_SalesContracts_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_SalesContracts_Amounts CHECK (ContractPrice > 0 AND DownPayment >= 0 AND AreaAtContract > 0),
    CONSTRAINT CK_SalesContracts_PaymentRules CHECK
    (
        (
            PaymentType = 1
            AND DownPayment = ContractPrice
            AND InstallmentCount IS NULL
            AND InstallmentIntervalMonths IS NULL
            AND FirstDueDate IS NULL
        )
        OR
        (
            PaymentType = 2
            AND DownPayment < ContractPrice
            AND InstallmentCount > 0
            AND InstallmentIntervalMonths > 0
            AND FirstDueDate IS NOT NULL
        )
    )
);
GO

CREATE INDEX IX_SalesContracts_Person ON dbo.SalesContracts(PersonId, ContractDate DESC);
GO


/* ============================================================
   7. SALE INSTALLMENTS
   Rule (Service): SUM(Amount) + DownPayment = ContractPrice
   ============================================================ */
CREATE TABLE dbo.SaleInstallments
(
    SaleInstallmentId BIGINT IDENTITY(1,1) NOT NULL,
    SalesContractId   BIGINT NOT NULL,
    InstallmentNumber INT NOT NULL,
    DueDate           DATE NOT NULL,
    Amount            DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_SaleInstallments PRIMARY KEY CLUSTERED (SaleInstallmentId),
    CONSTRAINT UQ_SaleInstallments_Contract_Number UNIQUE (SalesContractId, InstallmentNumber),
    CONSTRAINT FK_SaleInstallments_SalesContracts
        FOREIGN KEY (SalesContractId) REFERENCES dbo.SalesContracts(SalesContractId) ON DELETE CASCADE,
    CONSTRAINT CK_SaleInstallments CHECK (InstallmentNumber > 0 AND Amount > 0)
);
GO

CREATE INDEX IX_SaleInstallments_DueDate ON dbo.SaleInstallments(DueDate);
GO


/* ============================================================
   8. RENTAL CONTRACTS
   Duration is in months (UI converts years x 12). EndDate is computed.
   Contract status (active / expired / terminated early) is computed
   in vw_RentalContractStatus.
   ============================================================ */
CREATE TABLE dbo.RentalContracts
(
    RentalContractId BIGINT IDENTITY(1,1) NOT NULL,
    ContractDate     DATE NOT NULL CONSTRAINT DF_RentalContracts_Date DEFAULT (CONVERT(DATE, SYSDATETIME())),

    ApartmentId BIGINT NOT NULL,
    PersonId    BIGINT NOT NULL,                 -- tenant

    StartDate      DATE NOT NULL,
    DurationMonths INT  NOT NULL,
    EndDate AS DATEADD(DAY, -1, DATEADD(MONTH, DurationMonths, StartDate)) PERSISTED,

    RentAmount            DECIMAL(18,2) NOT NULL,
    PaymentIntervalMonths INT NOT NULL,
    FirstDueDate          DATE NOT NULL,

    SecurityDepositAgreed DECIMAL(18,2) NOT NULL CONSTRAINT DF_RentalContracts_Deposit DEFAULT (0),

    -- Handover / return
    DeliveryDate  DATE NULL,
    DeliveryNotes NVARCHAR(1000) NULL,
    ReturnDate    DATE NULL,
    ReturnNotes   NVARCHAR(1000) NULL,

    -- Early termination
    ActualTerminationDate DATE NULL,

    -- Deposit settlement (deducted amount = collected - refunded, computed)
    DepositRefundedAmount   DECIMAL(18,2) NULL,
    DepositSettlementDate   DATE NULL,
    DepositSettlementNotes  NVARCHAR(1000) NULL,

    Notes NVARCHAR(1000) NULL,

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_RentalContracts_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_RentalContracts PRIMARY KEY CLUSTERED (RentalContractId),
    CONSTRAINT FK_RentalContracts_Apartments FOREIGN KEY (ApartmentId) REFERENCES dbo.Apartments(ApartmentId),
    CONSTRAINT FK_RentalContracts_People FOREIGN KEY (PersonId) REFERENCES dbo.People(PersonId),
    CONSTRAINT FK_RentalContracts_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_RentalContracts_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_RentalContracts_Terms CHECK
    (
        DurationMonths > 0
        AND RentAmount > 0
        AND PaymentIntervalMonths > 0
        AND SecurityDepositAgreed >= 0
        AND FirstDueDate >= StartDate
    ),
    CONSTRAINT CK_RentalContracts_Dates CHECK
    (
        (ReturnDate IS NULL OR DeliveryDate IS NULL OR ReturnDate >= DeliveryDate)
        AND (ActualTerminationDate IS NULL OR ActualTerminationDate >= StartDate)
    ),
    CONSTRAINT CK_RentalContracts_DepositSettlement CHECK
    (
        (DepositSettlementDate IS NULL AND DepositRefundedAmount IS NULL AND DepositSettlementNotes IS NULL)
        OR
        (DepositSettlementDate IS NOT NULL AND DepositRefundedAmount IS NOT NULL AND DepositRefundedAmount >= 0)
    )
);
GO

CREATE INDEX IX_RentalContracts_Apartment ON dbo.RentalContracts(ApartmentId, StartDate DESC);
GO
CREATE INDEX IX_RentalContracts_Person ON dbo.RentalContracts(PersonId, ContractDate DESC);
GO


/* ============================================================
   9. RENTAL INSTALLMENTS
   ============================================================ */
CREATE TABLE dbo.RentalInstallments
(
    RentalInstallmentId BIGINT IDENTITY(1,1) NOT NULL,
    RentalContractId    BIGINT NOT NULL,
    InstallmentNumber   INT NOT NULL,
    PeriodStartDate     DATE NOT NULL,
    PeriodEndDate       DATE NOT NULL,
    DueDate             DATE NOT NULL,
    Amount              DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_RentalInstallments PRIMARY KEY CLUSTERED (RentalInstallmentId),
    CONSTRAINT UQ_RentalInstallments_Contract_Number UNIQUE (RentalContractId, InstallmentNumber),
    CONSTRAINT FK_RentalInstallments_RentalContracts
        FOREIGN KEY (RentalContractId) REFERENCES dbo.RentalContracts(RentalContractId) ON DELETE CASCADE,
    CONSTRAINT CK_RentalInstallments CHECK (InstallmentNumber > 0 AND Amount > 0 AND PeriodEndDate >= PeriodStartDate)
);
GO

CREATE INDEX IX_RentalInstallments_DueDate ON dbo.RentalInstallments(DueDate);
GO


/* ============================================================
   10. RECEIPTS  (money in from a customer)
   Receipt number = ReceiptId (UI formats it, e.g. R-000123).
   Total = SUM of its allocations (not stored).
   ============================================================ */
CREATE TABLE dbo.Receipts
(
    ReceiptId   BIGINT IDENTITY(1,1) NOT NULL,
    ReceiptDate DATE NOT NULL CONSTRAINT DF_Receipts_Date DEFAULT (CONVERT(DATE, SYSDATETIME())),
    PersonId    BIGINT NOT NULL,
    Notes       NVARCHAR(1000) NULL,

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_Receipts_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Receipts PRIMARY KEY CLUSTERED (ReceiptId),
    CONSTRAINT FK_Receipts_People FOREIGN KEY (PersonId) REFERENCES dbo.People(PersonId),
    CONSTRAINT FK_Receipts_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Receipts_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId)
);
GO

CREATE INDEX IX_Receipts_Person_Date ON dbo.Receipts(PersonId, ReceiptDate DESC);
GO
CREATE INDEX IX_Receipts_Date ON dbo.Receipts(ReceiptDate DESC);
GO


/* ============================================================
   11. RECEIPT ALLOCATIONS
   AllocationType -> target column:
   1 SaleDownPayment  -> SalesContractId
   2 SaleInstallment  -> SaleInstallmentId
   3 RentalInstallment-> RentalInstallmentId
   4 RentalDeposit    -> RentalContractId
   Partial payment allowed (Amount > 0 and <= remaining; checked by Service).
   NOTE: no cascade from contracts/installments (would create multiple
   cascade paths); the Service deletes allocations first.
   ============================================================ */
CREATE TABLE dbo.ReceiptAllocations
(
    ReceiptAllocationId BIGINT IDENTITY(1,1) NOT NULL,
    ReceiptId           BIGINT NOT NULL,
    AllocationType      TINYINT NOT NULL,

    SalesContractId     BIGINT NULL,
    SaleInstallmentId   BIGINT NULL,
    RentalInstallmentId BIGINT NULL,
    RentalContractId    BIGINT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_ReceiptAllocations PRIMARY KEY CLUSTERED (ReceiptAllocationId),

    CONSTRAINT FK_ReceiptAllocations_Receipts
        FOREIGN KEY (ReceiptId) REFERENCES dbo.Receipts(ReceiptId) ON DELETE CASCADE,
    CONSTRAINT FK_ReceiptAllocations_SalesContracts
        FOREIGN KEY (SalesContractId) REFERENCES dbo.SalesContracts(SalesContractId),
    CONSTRAINT FK_ReceiptAllocations_SaleInstallments
        FOREIGN KEY (SaleInstallmentId) REFERENCES dbo.SaleInstallments(SaleInstallmentId),
    CONSTRAINT FK_ReceiptAllocations_RentalInstallments
        FOREIGN KEY (RentalInstallmentId) REFERENCES dbo.RentalInstallments(RentalInstallmentId),
    CONSTRAINT FK_ReceiptAllocations_RentalContracts
        FOREIGN KEY (RentalContractId) REFERENCES dbo.RentalContracts(RentalContractId),

    CONSTRAINT CK_ReceiptAllocations_Amount CHECK (Amount > 0),
    CONSTRAINT CK_ReceiptAllocations_Target CHECK
    (
        (AllocationType = 1 AND SalesContractId IS NOT NULL AND SaleInstallmentId IS NULL
                            AND RentalInstallmentId IS NULL AND RentalContractId IS NULL)
        OR
        (AllocationType = 2 AND SaleInstallmentId IS NOT NULL AND SalesContractId IS NULL
                            AND RentalInstallmentId IS NULL AND RentalContractId IS NULL)
        OR
        (AllocationType = 3 AND RentalInstallmentId IS NOT NULL AND SalesContractId IS NULL
                            AND SaleInstallmentId IS NULL AND RentalContractId IS NULL)
        OR
        (AllocationType = 4 AND RentalContractId IS NOT NULL AND SalesContractId IS NULL
                            AND SaleInstallmentId IS NULL AND RentalInstallmentId IS NULL)
    )
);
GO

CREATE INDEX IX_ReceiptAllocations_Receipt ON dbo.ReceiptAllocations(ReceiptId);
GO
CREATE INDEX IX_ReceiptAllocations_SalesContract ON dbo.ReceiptAllocations(SalesContractId)
    WHERE SalesContractId IS NOT NULL;
GO
CREATE INDEX IX_ReceiptAllocations_SaleInstallment ON dbo.ReceiptAllocations(SaleInstallmentId)
    WHERE SaleInstallmentId IS NOT NULL;
GO
CREATE INDEX IX_ReceiptAllocations_RentalInstallment ON dbo.ReceiptAllocations(RentalInstallmentId)
    WHERE RentalInstallmentId IS NOT NULL;
GO
CREATE INDEX IX_ReceiptAllocations_RentalContract ON dbo.ReceiptAllocations(RentalContractId)
    WHERE RentalContractId IS NOT NULL;
GO


/* ============================================================
   12. ITEMS  (single main warehouse; stock is computed)
   ============================================================ */
CREATE TABLE dbo.Items
(
    ItemId       BIGINT IDENTITY(1,1) NOT NULL,
    ItemName     NVARCHAR(200) NOT NULL,
    Category     TINYINT NOT NULL,               -- ItemCategory enum
    Unit         TINYINT NOT NULL,               -- ItemUnit enum
    MinimumStock DECIMAL(18,3) NOT NULL CONSTRAINT DF_Items_MinimumStock DEFAULT (0),
    Notes        NVARCHAR(500) NULL,
    IsActive     BIT NOT NULL CONSTRAINT DF_Items_IsActive DEFAULT (1),

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_Items_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Items PRIMARY KEY CLUSTERED (ItemId),
    CONSTRAINT UQ_Items_Name UNIQUE (ItemName),
    CONSTRAINT FK_Items_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Items_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Items_Name CHECK (LEN(LTRIM(RTRIM(ItemName))) > 0),
    CONSTRAINT CK_Items_Category CHECK (Category BETWEEN 1 AND 9),
    CONSTRAINT CK_Items_Unit CHECK (Unit BETWEEN 1 AND 10),
    CONSTRAINT CK_Items_MinimumStock CHECK (MinimumStock >= 0)
);
GO


/* ============================================================
   13. PURCHASE INVOICES  (purchase from supplier = increases debt)
   SubTotal / TotalAmount are computed in vw_PurchaseInvoiceBalances.
   ============================================================ */
CREATE TABLE dbo.PurchaseInvoices
(
    PurchaseInvoiceId     BIGINT IDENTITY(1,1) NOT NULL,
    InvoiceDate           DATE NOT NULL CONSTRAINT DF_PurchaseInvoices_Date DEFAULT (CONVERT(DATE, SYSDATETIME())),
    PersonId              BIGINT NOT NULL,       -- supplier
    SupplierInvoiceNumber NVARCHAR(100) NULL,    -- supplier's paper invoice number

    DiscountAmount  DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseInvoices_Discount DEFAULT (0),
    AdditionalCosts DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseInvoices_Additional DEFAULT (0),
    Notes           NVARCHAR(1000) NULL,

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_PurchaseInvoices_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_PurchaseInvoices PRIMARY KEY CLUSTERED (PurchaseInvoiceId),
    CONSTRAINT FK_PurchaseInvoices_People FOREIGN KEY (PersonId) REFERENCES dbo.People(PersonId),
    CONSTRAINT FK_PurchaseInvoices_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_PurchaseInvoices_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_PurchaseInvoices_Amounts CHECK (DiscountAmount >= 0 AND AdditionalCosts >= 0)
);
GO

CREATE UNIQUE INDEX UX_PurchaseInvoices_SupplierInvoiceNumber
ON dbo.PurchaseInvoices(PersonId, SupplierInvoiceNumber)
WHERE SupplierInvoiceNumber IS NOT NULL;
GO
CREATE INDEX IX_PurchaseInvoices_Person_Date ON dbo.PurchaseInvoices(PersonId, InvoiceDate DESC);
GO


/* ============================================================
   14. PURCHASE INVOICE ITEMS
   ============================================================ */
CREATE TABLE dbo.PurchaseInvoiceItems
(
    PurchaseInvoiceItemId BIGINT IDENTITY(1,1) NOT NULL,
    PurchaseInvoiceId     BIGINT NOT NULL,
    ItemId                BIGINT NOT NULL,

    Quantity       DECIMAL(18,3) NOT NULL,
    UnitCost       DECIMAL(18,4) NOT NULL,
    DiscountAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_PurchaseInvoiceItems_Discount DEFAULT (0),

    LineTotal AS CAST(Quantity * UnitCost - DiscountAmount AS DECIMAL(18,2)) PERSISTED,

    CONSTRAINT PK_PurchaseInvoiceItems PRIMARY KEY CLUSTERED (PurchaseInvoiceItemId),
    CONSTRAINT FK_PurchaseInvoiceItems_Invoices
        FOREIGN KEY (PurchaseInvoiceId) REFERENCES dbo.PurchaseInvoices(PurchaseInvoiceId) ON DELETE CASCADE,
    CONSTRAINT FK_PurchaseInvoiceItems_Items FOREIGN KEY (ItemId) REFERENCES dbo.Items(ItemId),
    CONSTRAINT CK_PurchaseInvoiceItems CHECK
    (
        Quantity > 0 AND UnitCost >= 0 AND DiscountAmount >= 0
        AND DiscountAmount <= Quantity * UnitCost
    )
);
GO

CREATE INDEX IX_PurchaseInvoiceItems_Invoice ON dbo.PurchaseInvoiceItems(PurchaseInvoiceId);
GO
CREATE INDEX IX_PurchaseInvoiceItems_Item ON dbo.PurchaseInvoiceItems(ItemId);
GO


/* ============================================================
   15. SUPPLIER PAYMENTS  (money out to a supplier = decreases debt)
   Payment number = SupplierPaymentId (UI formats it, e.g. P-000123).
   ============================================================ */
CREATE TABLE dbo.SupplierPayments
(
    SupplierPaymentId BIGINT IDENTITY(1,1) NOT NULL,
    PaymentDate       DATE NOT NULL CONSTRAINT DF_SupplierPayments_Date DEFAULT (CONVERT(DATE, SYSDATETIME())),
    PersonId          BIGINT NOT NULL,           -- supplier
    Notes             NVARCHAR(1000) NULL,

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_SupplierPayments_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_SupplierPayments PRIMARY KEY CLUSTERED (SupplierPaymentId),
    CONSTRAINT FK_SupplierPayments_People FOREIGN KEY (PersonId) REFERENCES dbo.People(PersonId),
    CONSTRAINT FK_SupplierPayments_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_SupplierPayments_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId)
);
GO

CREATE INDEX IX_SupplierPayments_Person_Date ON dbo.SupplierPayments(PersonId, PaymentDate DESC);
GO


/* ============================================================
   16. SUPPLIER PAYMENT ALLOCATIONS
   Service rules: invoice supplier = payment supplier;
   Amount <= remaining on the invoice.
   ============================================================ */
CREATE TABLE dbo.SupplierPaymentAllocations
(
    SupplierPaymentAllocationId BIGINT IDENTITY(1,1) NOT NULL,
    SupplierPaymentId           BIGINT NOT NULL,
    PurchaseInvoiceId           BIGINT NOT NULL,
    Amount                      DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_SupplierPaymentAllocations PRIMARY KEY CLUSTERED (SupplierPaymentAllocationId),
    CONSTRAINT UQ_SupplierPaymentAllocations UNIQUE (SupplierPaymentId, PurchaseInvoiceId),
    CONSTRAINT FK_SupplierPaymentAllocations_Payments
        FOREIGN KEY (SupplierPaymentId) REFERENCES dbo.SupplierPayments(SupplierPaymentId) ON DELETE CASCADE,
    CONSTRAINT FK_SupplierPaymentAllocations_Invoices
        FOREIGN KEY (PurchaseInvoiceId) REFERENCES dbo.PurchaseInvoices(PurchaseInvoiceId),
    CONSTRAINT CK_SupplierPaymentAllocations_Amount CHECK (Amount > 0)
);
GO

CREATE INDEX IX_SupplierPaymentAllocations_Invoice ON dbo.SupplierPaymentAllocations(PurchaseInvoiceId);
GO


/* ============================================================
   17. MATERIAL ISSUES  (stock -> building and/or apartment)
   ApartmentId NULL = issued to the building itself (stairs, facade...).
   If ApartmentId is set, it must belong to BuildingId.
   ============================================================ */
CREATE TABLE dbo.MaterialIssues
(
    MaterialIssueId BIGINT IDENTITY(1,1) NOT NULL,
    IssueDate       DATE NOT NULL CONSTRAINT DF_MaterialIssues_Date DEFAULT (CONVERT(DATE, SYSDATETIME())),
    BuildingId      BIGINT NOT NULL,
    ApartmentId     BIGINT NULL,
    Notes           NVARCHAR(1000) NULL,

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_MaterialIssues_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_MaterialIssues PRIMARY KEY CLUSTERED (MaterialIssueId),
    CONSTRAINT FK_MaterialIssues_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(BuildingId),
    CONSTRAINT FK_MaterialIssues_Apartments
        FOREIGN KEY (ApartmentId, BuildingId) REFERENCES dbo.Apartments(ApartmentId, BuildingId),
    CONSTRAINT FK_MaterialIssues_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_MaterialIssues_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId)
);
GO

CREATE INDEX IX_MaterialIssues_Building_Date ON dbo.MaterialIssues(BuildingId, IssueDate DESC);
GO
CREATE INDEX IX_MaterialIssues_Apartment ON dbo.MaterialIssues(ApartmentId) WHERE ApartmentId IS NOT NULL;
GO


/* ============================================================
   18. MATERIAL ISSUE ITEMS
   UnitCost is frozen at issue time (weighted average cost of purchases),
   calculated by the Service.
   ============================================================ */
CREATE TABLE dbo.MaterialIssueItems
(
    MaterialIssueItemId BIGINT IDENTITY(1,1) NOT NULL,
    MaterialIssueId     BIGINT NOT NULL,
    ItemId              BIGINT NOT NULL,
    Quantity            DECIMAL(18,3) NOT NULL,
    UnitCost            DECIMAL(18,4) NOT NULL,

    TotalCost AS CAST(Quantity * UnitCost AS DECIMAL(18,2)) PERSISTED,

    CONSTRAINT PK_MaterialIssueItems PRIMARY KEY CLUSTERED (MaterialIssueItemId),
    CONSTRAINT UQ_MaterialIssueItems_Issue_Item UNIQUE (MaterialIssueId, ItemId),
    CONSTRAINT FK_MaterialIssueItems_Issues
        FOREIGN KEY (MaterialIssueId) REFERENCES dbo.MaterialIssues(MaterialIssueId) ON DELETE CASCADE,
    CONSTRAINT FK_MaterialIssueItems_Items FOREIGN KEY (ItemId) REFERENCES dbo.Items(ItemId),
    CONSTRAINT CK_MaterialIssueItems CHECK (Quantity > 0 AND UnitCost >= 0)
);
GO

CREATE INDEX IX_MaterialIssueItems_Item ON dbo.MaterialIssueItems(ItemId);
GO


/* ============================================================
   19. EXPENSES  (linked to a building, optionally an apartment)
   Service fills BuildingId automatically from the apartment.
   ============================================================ */
CREATE TABLE dbo.Expenses
(
    ExpenseId   BIGINT IDENTITY(1,1) NOT NULL,
    ExpenseDate DATE NOT NULL CONSTRAINT DF_Expenses_Date DEFAULT (CONVERT(DATE, SYSDATETIME())),
    Category    TINYINT NOT NULL,                -- ExpenseCategory enum
    BuildingId  BIGINT NOT NULL,
    ApartmentId BIGINT NULL,
    Amount      DECIMAL(18,2) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,

    CreatedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_Expenses_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy  BIGINT NOT NULL,
    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,
    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Expenses PRIMARY KEY CLUSTERED (ExpenseId),
    CONSTRAINT FK_Expenses_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(BuildingId),
    CONSTRAINT FK_Expenses_Apartments
        FOREIGN KEY (ApartmentId, BuildingId) REFERENCES dbo.Apartments(ApartmentId, BuildingId),
    CONSTRAINT FK_Expenses_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_Expenses_ModifiedBy FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Expenses_Category CHECK (Category BETWEEN 1 AND 6),
    CONSTRAINT CK_Expenses_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Expenses_Description CHECK (LEN(LTRIM(RTRIM(Description))) > 0)
);
GO

CREATE INDEX IX_Expenses_Date ON dbo.Expenses(ExpenseDate DESC, Category);
GO
CREATE INDEX IX_Expenses_Building_Date ON dbo.Expenses(BuildingId, ExpenseDate DESC);
GO
CREATE INDEX IX_Expenses_Apartment ON dbo.Expenses(ApartmentId) WHERE ApartmentId IS NOT NULL;
GO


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
CREATE VIEW dbo.vw_SaleInstallmentDetails
AS
SELECT
    b.SaleInstallmentId,
    b.SalesContractId,
    b.BuildingId,
    BuildingName    = bl.BuildingName,
    b.ApartmentId,
    a.ApartmentNumber,
    b.PersonId,
    CustomerName    = p.FullName,
    CustomerPhone   = p.Phone,
    b.InstallmentNumber,
    b.DueDate,
    b.Amount,
    b.PaidAmount,
    b.RemainingAmount,
    b.IsOverdue,
    DaysOverdue = CASE WHEN b.IsOverdue = 1
                       THEN DATEDIFF(DAY, b.DueDate, CAST(GETDATE() AS DATE))
                       ELSE 0 END
FROM dbo.vw_SaleInstallmentBalances b
JOIN dbo.Buildings bl ON bl.BuildingId = b.BuildingId
JOIN dbo.Apartments a ON a.ApartmentId = b.ApartmentId
JOIN dbo.People p ON p.PersonId = b.PersonId;
GO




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

/* ---- Sales contracts: price / paid / remaining / completed ---- */
CREATE VIEW dbo.vw_SalesContractBalances
AS
SELECT
    sc.SalesContractId,
    sc.ContractDate,
    sc.ApartmentId,
    a.BuildingId,
    sc.PersonId,
    sc.PaymentType,
    sc.ContractPrice,
    sc.DownPayment,
    DownPaymentPaid   = ISNULL(d.Paid, 0),
    InstallmentsTotal = ISNULL(i.Total, 0),
    InstallmentsPaid  = ISNULL(i.Paid, 0),
    TotalPaid         = ISNULL(d.Paid, 0) + ISNULL(i.Paid, 0),
    RemainingAmount   = sc.ContractPrice - ISNULL(d.Paid, 0) - ISNULL(i.Paid, 0),
    IsCompleted = CAST(CASE WHEN sc.ContractPrice - ISNULL(d.Paid, 0) - ISNULL(i.Paid, 0) <= 0
                            THEN 1 ELSE 0 END AS BIT),
    HasOverdue  = CAST(CASE WHEN ISNULL(i.OverdueCount, 0) > 0 THEN 1 ELSE 0 END AS BIT)
FROM dbo.SalesContracts sc
JOIN dbo.Apartments a ON a.ApartmentId = sc.ApartmentId
OUTER APPLY (SELECT SUM(ra.Amount) AS Paid
             FROM dbo.ReceiptAllocations ra
             WHERE ra.SalesContractId = sc.SalesContractId) d
OUTER APPLY (SELECT SUM(b.Amount)     AS Total,
                    SUM(b.PaidAmount) AS Paid,
                    SUM(CASE WHEN b.IsOverdue = 1 THEN 1 ELSE 0 END) AS OverdueCount
             FROM dbo.vw_SaleInstallmentBalances b
             WHERE b.SalesContractId = sc.SalesContractId) i;
GO

/* ---- Rental installments ---- */
CREATE VIEW dbo.vw_RentalInstallmentBalances
AS
SELECT
    ri.RentalInstallmentId,
    ri.RentalContractId,
    rc.ApartmentId,
    rc.PersonId,
    ri.InstallmentNumber,
    ri.PeriodStartDate,
    ri.PeriodEndDate,
    ri.DueDate,
    ri.Amount,
    PaidAmount      = ISNULL(p.Paid, 0),
    RemainingAmount = ri.Amount - ISNULL(p.Paid, 0),
    IsOverdue = CAST(CASE WHEN ri.Amount - ISNULL(p.Paid, 0) > 0
                           AND ri.DueDate < CAST(GETDATE() AS DATE)
                          THEN 1 ELSE 0 END AS BIT)
FROM dbo.RentalInstallments ri
JOIN dbo.RentalContracts rc ON rc.RentalContractId = ri.RentalContractId
OUTER APPLY (SELECT SUM(ra.Amount) AS Paid
             FROM dbo.ReceiptAllocations ra
             WHERE ra.RentalInstallmentId = ri.RentalInstallmentId) p;
GO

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

/* ---- Purchase invoices: total / paid / remaining ---- */
CREATE VIEW dbo.vw_PurchaseInvoiceBalances
AS
SELECT
    pi.PurchaseInvoiceId,
    pi.InvoiceDate,
    pi.PersonId,
    pi.SupplierInvoiceNumber,
    SubTotal = ISNULL(l.SubTotal, 0),
    pi.DiscountAmount,
    pi.AdditionalCosts,
    TotalAmount     = ISNULL(l.SubTotal, 0) - pi.DiscountAmount + pi.AdditionalCosts,
    PaidAmount      = ISNULL(p.Paid, 0),
    RemainingAmount = ISNULL(l.SubTotal, 0) - pi.DiscountAmount + pi.AdditionalCosts - ISNULL(p.Paid, 0)
FROM dbo.PurchaseInvoices pi
OUTER APPLY (SELECT SUM(LineTotal) AS SubTotal
             FROM dbo.PurchaseInvoiceItems
             WHERE PurchaseInvoiceId = pi.PurchaseInvoiceId) l
OUTER APPLY (SELECT SUM(Amount) AS Paid
             FROM dbo.SupplierPaymentAllocations
             WHERE PurchaseInvoiceId = pi.PurchaseInvoiceId) p;
GO

/* ---- Item stock: purchased - issued, weighted average cost ---- */
CREATE VIEW dbo.vw_ItemStock
AS
SELECT
    i.ItemId,
    i.ItemName,
    i.Category,
    i.Unit,
    i.MinimumStock,
    i.IsActive,
    QuantityPurchased = ISNULL(p.Qty, 0),
    PurchasedCost     = ISNULL(p.Cost, 0),
    QuantityIssued    = ISNULL(s.Qty, 0),
    IssuedCost        = ISNULL(s.Cost, 0),
    QuantityOnHand    = ISNULL(p.Qty, 0) - ISNULL(s.Qty, 0),
    AverageUnitCost   = CASE WHEN ISNULL(p.Qty, 0) > 0
                             THEN CAST(p.Cost / p.Qty AS DECIMAL(18,4)) ELSE CAST(0 AS DECIMAL(18,4)) END,
    IsBelowMinimum    = CAST(CASE WHEN ISNULL(p.Qty, 0) - ISNULL(s.Qty, 0) < i.MinimumStock
                                  THEN 1 ELSE 0 END AS BIT)
FROM dbo.Items i
OUTER APPLY (SELECT SUM(Quantity) AS Qty, SUM(LineTotal) AS Cost
             FROM dbo.PurchaseInvoiceItems WHERE ItemId = i.ItemId) p
OUTER APPLY (SELECT SUM(Quantity) AS Qty, SUM(TotalCost) AS Cost
             FROM dbo.MaterialIssueItems WHERE ItemId = i.ItemId) s;
GO

/* ---- Apartment availability (computed)
   Availability: 1 Available | 2 Rented | 3 Sold | 4 SoldAndRented ---- */
CREATE VIEW dbo.vw_ApartmentStatus
AS
SELECT
    a.ApartmentId,
    a.BuildingId,
    a.FloorNumber,
    a.ApartmentNumber,
    a.BlockStatus,
    a.IsActive,
    f.IsSold,
    f.IsRented,
    Availability = CAST(CASE
                            WHEN f.IsSold = 1 AND f.IsRented = 1 THEN 4
                            WHEN f.IsSold = 1 THEN 3
                            WHEN f.IsRented = 1 THEN 2
                            ELSE 1 END AS TINYINT)
FROM dbo.Apartments a
CROSS APPLY (
    SELECT
        IsSold = CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.SalesContracts sc
                                        WHERE sc.ApartmentId = a.ApartmentId)
                           THEN 1 ELSE 0 END AS BIT),
        IsRented = CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.RentalContracts rc
                                          WHERE rc.ApartmentId = a.ApartmentId
                                            AND CAST(GETDATE() AS DATE) BETWEEN rc.StartDate AND rc.EndDate
                                            AND (rc.ActualTerminationDate IS NULL
                                                 OR rc.ActualTerminationDate > CAST(GETDATE() AS DATE)))
                             THEN 1 ELSE 0 END AS BIT)
) f;
GO

/* ---- Building profitability
   Profit = sales collected + rent collected - issued materials - expenses
   (security deposits are not income; unissued stock is not a cost) ---- */
CREATE VIEW dbo.vw_BuildingProfitability
AS
SELECT
    b.BuildingId,
    b.BuildingName,
    x.SalesCollected,
    x.RentCollected,
    x.MaterialsCost,
    x.ExpensesTotal,
    Profit = x.SalesCollected + x.RentCollected - x.MaterialsCost - x.ExpensesTotal
FROM dbo.Buildings b
CROSS APPLY (
    SELECT
        SalesCollected =
            ISNULL((SELECT SUM(ra.Amount)
                    FROM dbo.ReceiptAllocations ra
                    JOIN dbo.SalesContracts sc ON sc.SalesContractId = ra.SalesContractId
                    JOIN dbo.Apartments a ON a.ApartmentId = sc.ApartmentId
                    WHERE ra.AllocationType = 1 AND a.BuildingId = b.BuildingId), 0)
          + ISNULL((SELECT SUM(ra.Amount)
                    FROM dbo.ReceiptAllocations ra
                    JOIN dbo.SaleInstallments si ON si.SaleInstallmentId = ra.SaleInstallmentId
                    JOIN dbo.SalesContracts sc ON sc.SalesContractId = si.SalesContractId
                    JOIN dbo.Apartments a ON a.ApartmentId = sc.ApartmentId
                    WHERE ra.AllocationType = 2 AND a.BuildingId = b.BuildingId), 0),
        RentCollected =
            ISNULL((SELECT SUM(ra.Amount)
                    FROM dbo.ReceiptAllocations ra
                    JOIN dbo.RentalInstallments ri ON ri.RentalInstallmentId = ra.RentalInstallmentId
                    JOIN dbo.RentalContracts rc ON rc.RentalContractId = ri.RentalContractId
                    JOIN dbo.Apartments a ON a.ApartmentId = rc.ApartmentId
                    WHERE ra.AllocationType = 3 AND a.BuildingId = b.BuildingId), 0),
        MaterialsCost =
            ISNULL((SELECT SUM(mii.TotalCost)
                    FROM dbo.MaterialIssueItems mii
                    JOIN dbo.MaterialIssues mi ON mi.MaterialIssueId = mii.MaterialIssueId
                    WHERE mi.BuildingId = b.BuildingId), 0),
        ExpensesTotal =
            ISNULL((SELECT SUM(e.Amount)
                    FROM dbo.Expenses e
                    WHERE e.BuildingId = b.BuildingId), 0)
) x;
GO


/* ============================================================
   INITIAL DATA
   ============================================================ */
INSERT INTO dbo.Settings (SettingsId, CompanyName, AdminAutoLockMinutes, EmployeeAutoLockMinutes, BackupTime)
VALUES (1, N'اسم الشركة', NULL, 10, '23:00');
GO

PRINT N'Real Estate Management Database created successfully.';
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

        COALESCE(SUM(v.QuantityOnHand), 0)
            AS AvailableStock

    FROM vw_ItemStock v;

END;
GO
