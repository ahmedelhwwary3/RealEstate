
/* =========================================================
   Real Estate Management System
   Database V3 - Script 02
   Contracts & Finance
   Requires: Script 01
   ========================================================= */

USE RealEstateManagementDb;
GO

/* =========================================================
   1. DOCUMENT SEQUENCES
   ========================================================= */

CREATE TABLE dbo.DocumentSequences
(
    DocumentSequenceId INT IDENTITY(1,1) NOT NULL,
    DocumentType NVARCHAR(30) NOT NULL,
    SequenceYear SMALLINT NOT NULL,
    LastNumber INT NOT NULL DEFAULT (0),
    ModifiedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_DocumentSequences
        PRIMARY KEY CLUSTERED (DocumentSequenceId),

    CONSTRAINT UQ_DocumentSequences_Type_Year
        UNIQUE (DocumentType, SequenceYear),

    CONSTRAINT CK_DocumentSequences_Year
        CHECK (SequenceYear BETWEEN 0 AND 9999),

    CONSTRAINT CK_DocumentSequences_LastNumber
        CHECK (LastNumber >= 0)
);
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetNextDocumentNumber
    @DocumentType NVARCHAR(30),
    @SequenceYear SMALLINT,
    @NextNumber INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @@TRANCOUNT = 0
        THROW 52001, 'This procedure requires an active transaction.', 1;

    DECLARE @Numbers TABLE (LastNumber INT);

    UPDATE dbo.DocumentSequences WITH (UPDLOCK, HOLDLOCK)
    SET
        LastNumber = LastNumber + 1,
        ModifiedAt = SYSDATETIME()
    OUTPUT inserted.LastNumber INTO @Numbers
    WHERE DocumentType = @DocumentType
      AND SequenceYear = @SequenceYear;

    IF EXISTS (SELECT 1 FROM @Numbers)
    BEGIN
        SELECT TOP (1) @NextNumber = LastNumber
        FROM @Numbers;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.DocumentSequences
        (
            DocumentType,
            SequenceYear,
            LastNumber
        )
        VALUES
        (
            @DocumentType,
            @SequenceYear,
            1
        );

        SET @NextNumber = 1;
    END;
END;
GO


/* =========================================================
   2. SALES CONTRACTS
   ========================================================= */

CREATE TABLE dbo.SalesContracts
(
    SalesContractId BIGINT IDENTITY(1,1) NOT NULL,
    ContractNumber NVARCHAR(40) NOT NULL,
    ContractDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    ApartmentId BIGINT NOT NULL,
    PersonId BIGINT NOT NULL,

    PaymentType TINYINT NOT NULL,
    -- 1 Cash
    -- 2 Installments

    ContractPrice DECIMAL(18,2) NOT NULL,
    DownPayment DECIMAL(18,2) NOT NULL,

    InstallmentCount INT NULL,
    InstallmentInterval INT NULL,
    FirstDueDate DATE NULL,

    ExpectedHandoverDate DATE NULL,

    BuyerNameSnapshot NVARCHAR(150) NOT NULL,
    BuyerPhoneSnapshot NVARCHAR(30) NOT NULL,
    ApartmentNumberSnapshot NVARCHAR(30) NOT NULL,
    BuildingNameSnapshot NVARCHAR(150) NOT NULL,
    ApartmentAreaSnapshot DECIMAL(10,2) NOT NULL,
    CompanyNameSnapshot NVARCHAR(200) NOT NULL,

    ContractStatus TINYINT NOT NULL DEFAULT (1),
    -- 1 Active
    -- 2 Cancelled
    -- 3 Completed

    CancellationReason NVARCHAR(500) NULL,
    CancelledAt DATETIME2(0) NULL,
    CancelledBy BIGINT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_SalesContracts
        PRIMARY KEY CLUSTERED (SalesContractId),

    CONSTRAINT UQ_SalesContracts_ContractNumber
        UNIQUE (ContractNumber),

    CONSTRAINT FK_SalesContracts_Apartments
        FOREIGN KEY (ApartmentId)
        REFERENCES dbo.Apartments(ApartmentId),

    CONSTRAINT FK_SalesContracts_People
        FOREIGN KEY (PersonId)
        REFERENCES dbo.People(PersonId),

    CONSTRAINT FK_SalesContracts_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_SalesContracts_CancelledBy
        FOREIGN KEY (CancelledBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_SalesContracts_PaymentType
        CHECK (PaymentType IN (1,2)),

    CONSTRAINT CK_SalesContracts_Status
        CHECK (ContractStatus IN (1,2,3)),

    CONSTRAINT CK_SalesContracts_Price
        CHECK (ContractPrice > 0 AND DownPayment >= 0),

    CONSTRAINT CK_SalesContracts_PaymentRules
        CHECK
        (
            (
                PaymentType = 1
                AND DownPayment = ContractPrice
                AND InstallmentCount IS NULL
                AND InstallmentInterval IS NULL
                AND FirstDueDate IS NULL
            )
            OR
            (
                PaymentType = 2
                AND DownPayment > 0
                AND DownPayment < ContractPrice
                AND InstallmentCount > 0
                AND InstallmentInterval > 0
                AND FirstDueDate IS NOT NULL
            )
        ),

    CONSTRAINT CK_SalesContracts_Cancellation
        CHECK
        (
            (
                ContractStatus = 2
                AND CancelledAt IS NOT NULL
                AND CancelledBy IS NOT NULL
            )
            OR
            (
                ContractStatus <> 2
                AND CancelledAt IS NULL
                AND CancelledBy IS NULL
                AND CancellationReason IS NULL
            )
        )
);
GO

CREATE UNIQUE INDEX UX_SalesContracts_Apartment_NotCancelled
ON dbo.SalesContracts(ApartmentId)
WHERE ContractStatus <> 2;
GO

CREATE INDEX IX_SalesContracts_Person_Date
ON dbo.SalesContracts(PersonId, ContractDate DESC);
GO

CREATE INDEX IX_SalesContracts_Status_Date
ON dbo.SalesContracts(ContractStatus, ContractDate DESC);
GO


/* =========================================================
   3. SALE INSTALLMENTS
   ========================================================= */

CREATE TABLE dbo.SaleInstallments
(
    SaleInstallmentId BIGINT IDENTITY(1,1) NOT NULL,
    SalesContractId BIGINT NOT NULL,
    InstallmentNumber INT NOT NULL,
    DueDate DATE NOT NULL,
    OriginalAmount DECIMAL(18,2) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_SaleInstallments
        PRIMARY KEY CLUSTERED (SaleInstallmentId),

    CONSTRAINT FK_SaleInstallments_SalesContracts
        FOREIGN KEY (SalesContractId)
        REFERENCES dbo.SalesContracts(SalesContractId),

    CONSTRAINT UQ_SaleInstallments_Contract_Number
        UNIQUE (SalesContractId, InstallmentNumber),

    CONSTRAINT CK_SaleInstallments_Number
        CHECK (InstallmentNumber > 0),

    CONSTRAINT CK_SaleInstallments_Amount
        CHECK (OriginalAmount > 0)
);
GO

CREATE INDEX IX_SaleInstallments_DueDate
ON dbo.SaleInstallments(DueDate, SalesContractId);
GO


/* =========================================================
   4. RENTAL CONTRACTS
   ========================================================= */

CREATE TABLE dbo.RentalContracts
(
    RentalContractId BIGINT IDENTITY(1,1) NOT NULL,
    ContractNumber NVARCHAR(40) NOT NULL,
    ContractDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    ApartmentId BIGINT NOT NULL,
    PersonId BIGINT NOT NULL,

    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,

    DurationUnit TINYINT NOT NULL,
    -- 1 Days
    -- 2 Calendar Months

    DurationValue INT NOT NULL,

    RentAmount DECIMAL(18,2) NOT NULL,
    PaymentInterval INT NOT NULL,
    FirstDueDate DATE NOT NULL,

    SecurityDepositAgreed DECIMAL(18,2) NOT NULL DEFAULT (0),

    ExpectedHandoverDate DATE NULL,

    TenantNameSnapshot NVARCHAR(150) NOT NULL,
    TenantPhoneSnapshot NVARCHAR(30) NOT NULL,
    ApartmentNumberSnapshot NVARCHAR(30) NOT NULL,
    BuildingNameSnapshot NVARCHAR(150) NOT NULL,
    ApartmentAreaSnapshot DECIMAL(10,2) NOT NULL,
    CompanyNameSnapshot NVARCHAR(200) NOT NULL,

    ContractStatus TINYINT NOT NULL DEFAULT (1),
    -- 1 Active
    -- 2 Expired
    -- 3 Early Terminated
    -- 4 Cancelled
    -- 5 Completed

    CancellationReason NVARCHAR(500) NULL,
    CancelledAt DATETIME2(0) NULL,
    CancelledBy BIGINT NULL,

    ActualTerminationDate DATE NULL,
    TerminationReason NVARCHAR(500) NULL,
    TerminatedBy BIGINT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_RentalContracts
        PRIMARY KEY CLUSTERED (RentalContractId),

    CONSTRAINT UQ_RentalContracts_ContractNumber
        UNIQUE (ContractNumber),

    CONSTRAINT FK_RentalContracts_Apartments
        FOREIGN KEY (ApartmentId)
        REFERENCES dbo.Apartments(ApartmentId),

    CONSTRAINT FK_RentalContracts_People
        FOREIGN KEY (PersonId)
        REFERENCES dbo.People(PersonId),

    CONSTRAINT FK_RentalContracts_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_RentalContracts_CancelledBy
        FOREIGN KEY (CancelledBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_RentalContracts_TerminatedBy
        FOREIGN KEY (TerminatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_RentalContracts_Duration
        CHECK
        (
            DurationUnit IN (1,2)
            AND DurationValue > 0
            AND EndDate >= StartDate
        ),

    CONSTRAINT CK_RentalContracts_Payment
        CHECK
        (
            RentAmount > 0
            AND PaymentInterval > 0
            AND FirstDueDate >= StartDate
            AND FirstDueDate <= EndDate
            AND SecurityDepositAgreed >= 0
        ),

    CONSTRAINT CK_RentalContracts_Status
        CHECK (ContractStatus IN (1,2,3,4,5)),

    CONSTRAINT CK_RentalContracts_Cancellation
        CHECK
        (
            (
                ContractStatus = 4
                AND CancelledAt IS NOT NULL
                AND CancelledBy IS NOT NULL
            )
            OR
            (
                ContractStatus <> 4
                AND CancelledAt IS NULL
                AND CancelledBy IS NULL
                AND CancellationReason IS NULL
            )
        ),

    CONSTRAINT CK_RentalContracts_Termination
        CHECK
        (
            (
                ContractStatus = 3
                AND ActualTerminationDate IS NOT NULL
                AND TerminatedBy IS NOT NULL
            )
            OR
            (
                ContractStatus <> 3
                AND ActualTerminationDate IS NULL
                AND TerminatedBy IS NULL
                AND TerminationReason IS NULL
            )
        )
);
GO

CREATE INDEX IX_RentalContracts_Apartment_Status
ON dbo.RentalContracts(ApartmentId, ContractStatus);
GO

CREATE INDEX IX_RentalContracts_Person_Date
ON dbo.RentalContracts(PersonId, ContractDate DESC);
GO

CREATE INDEX IX_RentalContracts_Status_EndDate
ON dbo.RentalContracts(ContractStatus, EndDate);
GO


/* =========================================================
   5. RENTAL INSTALLMENTS
   ========================================================= */

CREATE TABLE dbo.RentalInstallments
(
    RentalInstallmentId BIGINT IDENTITY(1,1) NOT NULL,
    RentalContractId BIGINT NOT NULL,
    InstallmentNumber INT NOT NULL,

    PeriodStartDate DATE NOT NULL,
    PeriodEndDate DATE NOT NULL,
    DueDate DATE NOT NULL,

    OriginalAmount DECIMAL(18,2) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_RentalInstallments
        PRIMARY KEY CLUSTERED (RentalInstallmentId),

    CONSTRAINT FK_RentalInstallments_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts(RentalContractId),

    CONSTRAINT UQ_RentalInstallments_Contract_Number
        UNIQUE (RentalContractId, InstallmentNumber),

    CONSTRAINT CK_RentalInstallments_Period
        CHECK (PeriodEndDate >= PeriodStartDate),

    CONSTRAINT CK_RentalInstallments_Amount
        CHECK (OriginalAmount > 0 AND InstallmentNumber > 0)
);
GO

CREATE INDEX IX_RentalInstallments_DueDate
ON dbo.RentalInstallments(DueDate, RentalContractId);
GO


/* =========================================================
   6. RENT INCREASES
   ========================================================= */

CREATE TABLE dbo.RentalRentIncreases
(
    RentalRentIncreaseId BIGINT IDENTITY(1,1) NOT NULL,
    RentalContractId BIGINT NOT NULL,

    PreviousRentAmount DECIMAL(18,2) NOT NULL,
    NewRentAmount DECIMAL(18,2) NOT NULL,
    EffectiveDate DATE NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_RentalRentIncreases
        PRIMARY KEY CLUSTERED (RentalRentIncreaseId),

    CONSTRAINT UQ_RentalRentIncreases_Contract
        UNIQUE (RentalContractId),

    CONSTRAINT FK_RentalRentIncreases_Contracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts(RentalContractId),

    CONSTRAINT FK_RentalRentIncreases_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_RentalRentIncreases_Amounts
        CHECK
        (
            PreviousRentAmount > 0
            AND NewRentAmount > PreviousRentAmount
        )
);
GO


/* =========================================================
   7. APARTMENT HANDOVERS
   ========================================================= */

CREATE TABLE dbo.ApartmentHandovers
(
    ApartmentHandoverId BIGINT IDENTITY(1,1) NOT NULL,

    RentalContractId BIGINT NOT NULL,
    ApartmentId BIGINT NOT NULL,

    HandoverType TINYINT NOT NULL,
    -- 1 Delivery
    -- 2 Return

    HandoverDate DATE NOT NULL,

    ConditionStatus TINYINT NOT NULL,
    -- 1 Good
    -- 2 Needs Maintenance
    -- 3 Damaged

    DamageDescription NVARCHAR(1000) NULL,
    EstimatedDamageCost DECIMAL(18,2) NULL,
    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_ApartmentHandovers
        PRIMARY KEY CLUSTERED (ApartmentHandoverId),

    CONSTRAINT FK_ApartmentHandovers_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts(RentalContractId),

    CONSTRAINT FK_ApartmentHandovers_Apartments
        FOREIGN KEY (ApartmentId)
        REFERENCES dbo.Apartments(ApartmentId),

    CONSTRAINT FK_ApartmentHandovers_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT UQ_ApartmentHandovers_Contract_Type
        UNIQUE (RentalContractId, HandoverType),

    CONSTRAINT CK_ApartmentHandovers_Type
        CHECK (HandoverType IN (1,2)),

    CONSTRAINT CK_ApartmentHandovers_Condition
        CHECK (ConditionStatus IN (1,2,3)),

    CONSTRAINT CK_ApartmentHandovers_Damage
        CHECK (EstimatedDamageCost IS NULL OR EstimatedDamageCost >= 0)
);
GO

CREATE INDEX IX_ApartmentHandovers_Apartment_Date
ON dbo.ApartmentHandovers(ApartmentId, HandoverDate DESC);
GO


/* =========================================================
   8. RENTAL DEPOSIT SETTLEMENTS
   ========================================================= */

CREATE TABLE dbo.RentalDepositSettlements
(
    RentalDepositSettlementId BIGINT IDENTITY(1,1) NOT NULL,
    RentalContractId BIGINT NOT NULL,

    RetainedAmount DECIMAL(18,2) NOT NULL,
    RefundAmount DECIMAL(18,2) NOT NULL,

    DamageDescription NVARCHAR(1000) NULL,
    EstimatedDamageCost DECIMAL(18,2) NULL,

    SettlementDate DATE NOT NULL,
    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_RentalDepositSettlements
        PRIMARY KEY CLUSTERED (RentalDepositSettlementId),

    CONSTRAINT UQ_RentalDepositSettlements_Contract
        UNIQUE (RentalContractId),

    CONSTRAINT FK_RentalDepositSettlements_Contracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts(RentalContractId),

    CONSTRAINT CK_RentalDepositSettlements_Amounts
        CHECK
        (
            RetainedAmount >= 0
            AND RefundAmount >= 0
        )
);
GO


/* =========================================================
   9. RECEIPTS
   ========================================================= */

CREATE TABLE dbo.Receipts
(
    ReceiptId BIGINT IDENTITY(1,1) NOT NULL,
    ReceiptNumber NVARCHAR(40) NOT NULL,

    ReceiptType TINYINT NOT NULL,
    -- 1 Sale Down Payment / Cash Sale
    -- 2 Sale Installment
    -- 3 Sale Additional Payment
    -- 4 Rental Collection
    -- 5 Security Deposit
    -- 6 Other Collection

    ReceiptDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    PersonId BIGINT NULL,
    PersonNameSnapshot NVARCHAR(150) NOT NULL,
    PersonPhoneSnapshot NVARCHAR(30) NULL,

    Amount DECIMAL(18,2) NOT NULL,

    PaymentMethod TINYINT NOT NULL DEFAULT (1),
    -- 1 Cash

    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_Receipts
        PRIMARY KEY CLUSTERED (ReceiptId),

    CONSTRAINT UQ_Receipts_Number
        UNIQUE (ReceiptNumber),

    CONSTRAINT FK_Receipts_People
        FOREIGN KEY (PersonId)
        REFERENCES dbo.People(PersonId),

    CONSTRAINT FK_Receipts_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_Receipts_Type
        CHECK (ReceiptType IN (1,2,3,4,5,6)),

    CONSTRAINT CK_Receipts_Amount
        CHECK (Amount > 0),

    CONSTRAINT CK_Receipts_PaymentMethod
        CHECK (PaymentMethod = 1)
);
GO

CREATE INDEX IX_Receipts_Date_Type
ON dbo.Receipts(ReceiptDate, ReceiptType);
GO

CREATE INDEX IX_Receipts_Person_Date
ON dbo.Receipts(PersonId, ReceiptDate DESC);
GO


/* =========================================================
   10. SALE ADDITIONAL PAYMENTS
   ========================================================= */

CREATE TABLE dbo.SaleAdditionalPayments
(
    SaleAdditionalPaymentId BIGINT IDENTITY(1,1) NOT NULL,
    SalesContractId BIGINT NOT NULL,
    ReceiptId BIGINT NOT NULL,

    PaymentDate DATE NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Notes NVARCHAR(500) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_SaleAdditionalPayments
        PRIMARY KEY CLUSTERED (SaleAdditionalPaymentId),

    CONSTRAINT UQ_SaleAdditionalPayments_Receipt
        UNIQUE (ReceiptId),

    CONSTRAINT FK_SaleAdditionalPayments_Contracts
        FOREIGN KEY (SalesContractId)
        REFERENCES dbo.SalesContracts(SalesContractId),

    CONSTRAINT FK_SaleAdditionalPayments_Receipts
        FOREIGN KEY (ReceiptId)
        REFERENCES dbo.Receipts(ReceiptId),

    CONSTRAINT FK_SaleAdditionalPayments_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_SaleAdditionalPayments_Amount
        CHECK (Amount > 0)
);
GO


/* =========================================================
   11. RECEIPT ALLOCATIONS
   ========================================================= */

CREATE TABLE dbo.ReceiptAllocations
(
    ReceiptAllocationId BIGINT IDENTITY(1,1) NOT NULL,
    ReceiptId BIGINT NOT NULL,

    AllocationType TINYINT NOT NULL,
    -- 1 Sale Contract
    -- 2 Sale Installment
    -- 3 Sale Additional Payment
    -- 4 Rental Installment
    -- 5 Rental Contract / Deposit

    SalesContractId BIGINT NULL,
    SaleInstallmentId BIGINT NULL,
    SaleAdditionalPaymentId BIGINT NULL,

    RentalContractId BIGINT NULL,
    RentalInstallmentId BIGINT NULL,

    AllocatedAmount DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_ReceiptAllocations
        PRIMARY KEY CLUSTERED (ReceiptAllocationId),

    CONSTRAINT FK_ReceiptAllocations_Receipts
        FOREIGN KEY (ReceiptId)
        REFERENCES dbo.Receipts(ReceiptId),

    CONSTRAINT FK_ReceiptAllocations_SalesContracts
        FOREIGN KEY (SalesContractId)
        REFERENCES dbo.SalesContracts(SalesContractId),

    CONSTRAINT FK_ReceiptAllocations_SaleInstallments
        FOREIGN KEY (SaleInstallmentId)
        REFERENCES dbo.SaleInstallments(SaleInstallmentId),

    CONSTRAINT FK_ReceiptAllocations_AdditionalPayments
        FOREIGN KEY (SaleAdditionalPaymentId)
        REFERENCES dbo.SaleAdditionalPayments(SaleAdditionalPaymentId),

    CONSTRAINT FK_ReceiptAllocations_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts(RentalContractId),

    CONSTRAINT FK_ReceiptAllocations_RentalInstallments
        FOREIGN KEY (RentalInstallmentId)
        REFERENCES dbo.RentalInstallments(RentalInstallmentId),

    CONSTRAINT CK_ReceiptAllocations_Amount
        CHECK (AllocatedAmount > 0),

    CONSTRAINT CK_ReceiptAllocations_OneTarget
        CHECK
        (
            (CASE WHEN SalesContractId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN SaleInstallmentId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN SaleAdditionalPaymentId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN RentalContractId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN RentalInstallmentId IS NOT NULL THEN 1 ELSE 0 END)
            = 1
        ),

    CONSTRAINT CK_ReceiptAllocations_Type
        CHECK
        (
            (AllocationType = 1 AND SalesContractId IS NOT NULL)
            OR (AllocationType = 2 AND SaleInstallmentId IS NOT NULL)
            OR (AllocationType = 3 AND SaleAdditionalPaymentId IS NOT NULL)
            OR (AllocationType = 4 AND RentalInstallmentId IS NOT NULL)
            OR (AllocationType = 5 AND RentalContractId IS NOT NULL)
        )
);
GO

CREATE INDEX IX_ReceiptAllocations_Receipt
ON dbo.ReceiptAllocations(ReceiptId);
GO

CREATE INDEX IX_ReceiptAllocations_SaleInstallment
ON dbo.ReceiptAllocations(SaleInstallmentId)
WHERE SaleInstallmentId IS NOT NULL;
GO

CREATE INDEX IX_ReceiptAllocations_RentalInstallment
ON dbo.ReceiptAllocations(RentalInstallmentId)
WHERE RentalInstallmentId IS NOT NULL;
GO


/* =========================================================
   12. EXPENSE CATEGORIES
   ========================================================= */

CREATE TABLE dbo.ExpenseCategories
(
    ExpenseCategoryId INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,

    Status TINYINT NOT NULL,
    -- 1 Active
    -- 2 Inactive
    -- 3 Deleted

    CONSTRAINT PK_ExpenseCategories
        PRIMARY KEY CLUSTERED (ExpenseCategoryId),

    CONSTRAINT CK_ExpenseCategories_Status
        CHECK (Status IN (1,2,3))
);
GO

CREATE UNIQUE INDEX UX_ExpenseCategories_Name
ON dbo.ExpenseCategories(CategoryName)
WHERE Status <> 3;
GO

CREATE INDEX IX_ExpenseCategories_Status
ON dbo.ExpenseCategories(Status);
GO


/* =========================================================
   13. EXPENSES
   ========================================================= */

CREATE TABLE dbo.Expenses
(
    ExpenseId BIGINT IDENTITY(1,1) NOT NULL,
    ExpenseNumber NVARCHAR(40) NOT NULL,

    ExpenseDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    ExpenseCategoryId INT NOT NULL,
    BuildingId BIGINT NULL,

    Amount DECIMAL(18,2) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_Expenses
        PRIMARY KEY CLUSTERED (ExpenseId),

    CONSTRAINT UQ_Expenses_Number
        UNIQUE (ExpenseNumber),

    CONSTRAINT FK_Expenses_Categories
        FOREIGN KEY (ExpenseCategoryId)
        REFERENCES dbo.ExpenseCategories(ExpenseCategoryId),

    CONSTRAINT FK_Expenses_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings(BuildingId),

    CONSTRAINT FK_Expenses_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_Expenses_Amount
        CHECK (Amount > 0)
);
GO

CREATE INDEX IX_Expenses_Date
ON dbo.Expenses(ExpenseDate DESC);
GO

CREATE INDEX IX_Expenses_Building_Date
ON dbo.Expenses(BuildingId, ExpenseDate DESC)
WHERE BuildingId IS NOT NULL;
GO


/* =========================================================
   14. OTHER INCOME CATEGORIES
   ========================================================= */

CREATE TABLE dbo.OtherIncomeCategories
(
    OtherIncomeCategoryId INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,

    Status TINYINT NOT NULL,
    -- 1 Active
    -- 2 Inactive
    -- 3 Deleted

    CONSTRAINT PK_OtherIncomeCategories
        PRIMARY KEY CLUSTERED (OtherIncomeCategoryId),

    CONSTRAINT CK_OtherIncomeCategories_Status
        CHECK (Status IN (1,2,3))
);
GO

CREATE UNIQUE INDEX UX_OtherIncomeCategories_Name
ON dbo.OtherIncomeCategories(CategoryName)
WHERE Status <> 3;
GO

CREATE INDEX IX_OtherIncomeCategories_Status
ON dbo.OtherIncomeCategories(Status);
GO


/* =========================================================
   15. OTHER INCOMES
   ========================================================= */

CREATE TABLE dbo.OtherIncomes
(
    OtherIncomeId BIGINT IDENTITY(1,1) NOT NULL,
    IncomeNumber NVARCHAR(40) NOT NULL,

    IncomeDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    OtherIncomeCategoryId INT NOT NULL,
    BuildingId BIGINT NULL,

    Amount DECIMAL(18,2) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_OtherIncomes
        PRIMARY KEY CLUSTERED (OtherIncomeId),

    CONSTRAINT UQ_OtherIncomes_Number
        UNIQUE (IncomeNumber),

    CONSTRAINT FK_OtherIncomes_Categories
        FOREIGN KEY (OtherIncomeCategoryId)
        REFERENCES dbo.OtherIncomeCategories(OtherIncomeCategoryId),

    CONSTRAINT FK_OtherIncomes_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings(BuildingId),

    CONSTRAINT FK_OtherIncomes_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_OtherIncomes_Amount
        CHECK (Amount > 0)
);
GO

CREATE INDEX IX_OtherIncomes_Date
ON dbo.OtherIncomes(IncomeDate DESC);
GO

CREATE INDEX IX_OtherIncomes_Building_Date
ON dbo.OtherIncomes(BuildingId, IncomeDate DESC)
WHERE BuildingId IS NOT NULL;
GO


/* =========================================================
   16. RENTAL DEPOSIT REFUNDS / CUSTOMER REFUNDS
   ========================================================= */

CREATE TABLE dbo.CustomerRefunds
(
    CustomerRefundId BIGINT IDENTITY(1,1) NOT NULL,
    RefundNumber NVARCHAR(40) NOT NULL,

    RefundType TINYINT NOT NULL,
    -- 1 Sales Contract Refund
    -- 2 Rental Contract Refund
    -- 3 Security Deposit Refund

    SalesContractId BIGINT NULL,
    RentalContractId BIGINT NULL,
    RentalDepositSettlementId BIGINT NULL,

    PersonId BIGINT NOT NULL,
    PersonNameSnapshot NVARCHAR(150) NOT NULL,

    RefundDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),
    Amount DECIMAL(18,2) NOT NULL,

    Reason NVARCHAR(1000) NULL,
    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_CustomerRefunds
        PRIMARY KEY CLUSTERED (CustomerRefundId),

    CONSTRAINT UQ_CustomerRefunds_Number
        UNIQUE (RefundNumber),

    CONSTRAINT FK_CustomerRefunds_People
        FOREIGN KEY (PersonId)
        REFERENCES dbo.People(PersonId),

    CONSTRAINT FK_CustomerRefunds_SalesContracts
        FOREIGN KEY (SalesContractId)
        REFERENCES dbo.SalesContracts(SalesContractId),

    CONSTRAINT FK_CustomerRefunds_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts(RentalContractId),

    CONSTRAINT FK_CustomerRefunds_DepositSettlements
        FOREIGN KEY (RentalDepositSettlementId)
        REFERENCES dbo.RentalDepositSettlements(RentalDepositSettlementId),

    CONSTRAINT CK_CustomerRefunds_Type
        CHECK
        (
            (RefundType = 1 AND SalesContractId IS NOT NULL
             AND RentalContractId IS NULL
             AND RentalDepositSettlementId IS NULL)
            OR
            (RefundType = 2 AND RentalContractId IS NOT NULL
             AND SalesContractId IS NULL
             AND RentalDepositSettlementId IS NULL)
            OR
            (RefundType = 3 AND RentalDepositSettlementId IS NOT NULL
             AND SalesContractId IS NULL
             AND RentalContractId IS NULL)
        ),

    CONSTRAINT CK_CustomerRefunds_Amount
        CHECK (Amount > 0)
);
GO

CREATE INDEX IX_CustomerRefunds_SalesContract
ON dbo.CustomerRefunds(SalesContractId)
WHERE SalesContractId IS NOT NULL;
GO

CREATE INDEX IX_CustomerRefunds_RentalContract
ON dbo.CustomerRefunds(RentalContractId)
WHERE RentalContractId IS NOT NULL;
GO


/* =========================================================
   17. CASH TRANSACTIONS
   ========================================================= */

CREATE TABLE dbo.CashTransactions
(
    CashTransactionId BIGINT IDENTITY(1,1) NOT NULL,

    TransactionDate DATE NOT NULL,

    Direction TINYINT NOT NULL,
    -- 1 Cash In
    -- 2 Cash Out

    SourceType TINYINT NOT NULL,
    -- 1 Receipt
    -- 2 Expense
    -- 3 Other Income
    -- 4 Customer Refund
    -- 5 Financial Reversal
    -- 6 Supplier Payment
    -- 7 Purchase Return Refund

    SourceDocumentId BIGINT NOT NULL,
    SourceDocumentNumber NVARCHAR(40) NOT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_CashTransactions
        PRIMARY KEY CLUSTERED (CashTransactionId),

    CONSTRAINT CK_CashTransactions_Direction
        CHECK (Direction IN (1,2)),

    CONSTRAINT CK_CashTransactions_SourceType
        CHECK (SourceType IN (1,2,3,4,5,6,7)),

    CONSTRAINT CK_CashTransactions_Amount
        CHECK (Amount > 0)
);
GO

CREATE UNIQUE INDEX UX_CashTransactions_Source
ON dbo.CashTransactions(SourceType, SourceDocumentId);
GO

CREATE INDEX IX_CashTransactions_Date_Direction
ON dbo.CashTransactions(TransactionDate, Direction);
GO


/* =========================================================
   18. FINANCIAL REVERSALS
   ========================================================= */

CREATE TABLE dbo.FinancialReversals
(
    FinancialReversalId BIGINT IDENTITY(1,1) NOT NULL,

    OriginalDocumentType TINYINT NOT NULL,
    -- 1 Receipt
    -- 2 Expense
    -- 3 Other Income
    -- 4 Supplier Payment
    -- 5 Purchase Return Refund

    OriginalDocumentId BIGINT NOT NULL,
    OriginalDocumentNumber NVARCHAR(40) NOT NULL,

    ReversalNumber NVARCHAR(50) NOT NULL,
    ReversalDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    Reason NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_FinancialReversals
        PRIMARY KEY CLUSTERED (FinancialReversalId),

    CONSTRAINT UQ_FinancialReversals_Original
        UNIQUE (OriginalDocumentType, OriginalDocumentId),

    CONSTRAINT UQ_FinancialReversals_Number
        UNIQUE (ReversalNumber),

    CONSTRAINT FK_FinancialReversals_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_FinancialReversals_Type
        CHECK (OriginalDocumentType IN (1,2,3,4,5))
);
GO

CREATE INDEX IX_FinancialReversals_Date
ON dbo.FinancialReversals(ReversalDate DESC);
GO
