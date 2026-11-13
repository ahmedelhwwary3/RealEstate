
/* =========================================================
   RealEstateManagementDb
   Script 04 - Financial Tables
   SQL Server

   Requires:
   01_Core.sql
   02_RealEstate.sql
   03_Contracts.sql
   ========================================================= */

USE [RealEstateManagementDb];
GO

/* =========================================================
   1. Receipts
   ========================================================= */

CREATE TABLE dbo.Receipts
(
    ReceiptId BIGINT IDENTITY(1,1) NOT NULL,

    ReceiptNumber NVARCHAR(30) NOT NULL,

    /*
       1 = Sale Down Payment
       2 = Sale Installment
       3 = Sale Additional Payment
       4 = Rent Collection
       5 = Security Deposit
       6 = Other Collection
    */
    ReceiptType TINYINT NOT NULL,

    ReceiptDate DATE NOT NULL,

    PersonId BIGINT NOT NULL,

    PersonNameSnapshot NVARCHAR(150) NOT NULL,
    PersonPhoneSnapshot NVARCHAR(30) NULL,

    Amount DECIMAL(18,2) NOT NULL,

    -- 1 = Cash
    PaymentMethod TINYINT NOT NULL
        CONSTRAINT DF_Receipts_PaymentMethod DEFAULT (1),

    Notes NVARCHAR(500) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Receipts_CreatedAt DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_Receipts
        PRIMARY KEY CLUSTERED (ReceiptId),

    CONSTRAINT UQ_Receipts_ReceiptNumber
        UNIQUE (ReceiptNumber),

    CONSTRAINT FK_Receipts_People
        FOREIGN KEY (PersonId)
        REFERENCES dbo.People (PersonId),

    CONSTRAINT FK_Receipts_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_Receipts_Type
        CHECK (ReceiptType IN (1, 2, 3, 4, 5, 6)),

    CONSTRAINT CK_Receipts_Amount
        CHECK (Amount > 0),

    CONSTRAINT CK_Receipts_PaymentMethod
        CHECK (PaymentMethod = 1),

    CONSTRAINT CK_Receipts_PersonName
        CHECK (LEN(LTRIM(RTRIM(PersonNameSnapshot))) > 0)
);
GO

CREATE INDEX IX_Receipts_Person_Date
ON dbo.Receipts (PersonId, ReceiptDate);
GO

CREATE INDEX IX_Receipts_Type_Date
ON dbo.Receipts (ReceiptType, ReceiptDate);
GO


/* =========================================================
   2. ReceiptAllocations
   Each allocation targets exactly one object.
   ========================================================= */

CREATE TABLE dbo.ReceiptAllocations
(
    ReceiptAllocationId BIGINT IDENTITY(1,1) NOT NULL,

    ReceiptId BIGINT NOT NULL,

    SalesContractId BIGINT NULL,
    SaleInstallmentId BIGINT NULL,

    RentalContractId BIGINT NULL,
    RentalInstallmentId BIGINT NULL,

    AllocatedAmount DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_ReceiptAllocations
        PRIMARY KEY CLUSTERED (ReceiptAllocationId),

    CONSTRAINT FK_ReceiptAllocations_Receipts
        FOREIGN KEY (ReceiptId)
        REFERENCES dbo.Receipts (ReceiptId),

    CONSTRAINT FK_ReceiptAllocations_SalesContracts
        FOREIGN KEY (SalesContractId)
        REFERENCES dbo.SalesContracts (SalesContractId),

    CONSTRAINT FK_ReceiptAllocations_SaleInstallments
        FOREIGN KEY (SaleInstallmentId)
        REFERENCES dbo.SaleInstallments (SaleInstallmentId),

    CONSTRAINT FK_ReceiptAllocations_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts (RentalContractId),

    CONSTRAINT FK_ReceiptAllocations_RentalInstallments
        FOREIGN KEY (RentalInstallmentId)
        REFERENCES dbo.RentalInstallments (RentalInstallmentId),

    CONSTRAINT CK_ReceiptAllocations_Amount
        CHECK (AllocatedAmount > 0),

    CONSTRAINT CK_ReceiptAllocations_OneTarget
        CHECK
        (
            (CASE WHEN SalesContractId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN SaleInstallmentId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN RentalContractId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN RentalInstallmentId IS NOT NULL THEN 1 ELSE 0 END)
            = 1
        )
);
GO

CREATE INDEX IX_ReceiptAllocations_Receipt
ON dbo.ReceiptAllocations (ReceiptId);
GO

CREATE INDEX IX_ReceiptAllocations_SaleInstallment
ON dbo.ReceiptAllocations (SaleInstallmentId)
WHERE SaleInstallmentId IS NOT NULL;
GO

CREATE INDEX IX_ReceiptAllocations_RentalInstallment
ON dbo.ReceiptAllocations (RentalInstallmentId)
WHERE RentalInstallmentId IS NOT NULL;
GO

CREATE INDEX IX_ReceiptAllocations_SalesContract
ON dbo.ReceiptAllocations (SalesContractId)
WHERE SalesContractId IS NOT NULL;
GO

CREATE INDEX IX_ReceiptAllocations_RentalContract
ON dbo.ReceiptAllocations (RentalContractId)
WHERE RentalContractId IS NOT NULL;
GO


/* =========================================================
   3. Link SaleAdditionalPayments to Receipts
   One additional payment has exactly one receipt.
   ========================================================= */

ALTER TABLE dbo.SaleAdditionalPayments
ADD CONSTRAINT FK_SaleAdditionalPayments_Receipts
    FOREIGN KEY (ReceiptId)
    REFERENCES dbo.Receipts (ReceiptId);
GO

CREATE UNIQUE INDEX UX_SaleAdditionalPayments_Receipt
ON dbo.SaleAdditionalPayments (ReceiptId)
WHERE ReceiptId IS NOT NULL;
GO


/* =========================================================
   4. FinancialReversals
   Full reversal of an original financial document.

   OriginalDocumentType:
   1 = Receipt
   2 = Expense
   3 = Other Income
   4 = Supplier Payment (reserved)
   5 = Purchase Return Cash Refund (reserved)
   ========================================================= */

CREATE TABLE dbo.FinancialReversals
(
    FinancialReversalId BIGINT IDENTITY(1,1) NOT NULL,

    OriginalDocumentType TINYINT NOT NULL,
    OriginalDocumentId BIGINT NOT NULL,

    OriginalDocumentNumber NVARCHAR(30) NOT NULL,
    ReversalNumber NVARCHAR(40) NOT NULL,

    ReversalDate DATE NOT NULL,

    Reason NVARCHAR(500) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_FinancialReversals_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_FinancialReversals
        PRIMARY KEY CLUSTERED (FinancialReversalId),

    CONSTRAINT FK_FinancialReversals_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_FinancialReversals_DocumentType
        CHECK (OriginalDocumentType IN (1, 2, 3, 4, 5))
);
GO

CREATE UNIQUE INDEX UX_FinancialReversals_OriginalDocument
ON dbo.FinancialReversals
(
    OriginalDocumentType,
    OriginalDocumentId
);
GO

CREATE UNIQUE INDEX UX_FinancialReversals_ReversalNumber
ON dbo.FinancialReversals (ReversalNumber);
GO


/* =========================================================
   5. CustomerRefunds
   RefundType:
   1 = Sales Contract Refund
   2 = Rental Contract Refund
   3 = Security Deposit Refund

   Exactly one parent reference is required.
   Admin-only operation: no CreatedBy field.
   ========================================================= */

CREATE TABLE dbo.CustomerRefunds
(
    CustomerRefundId BIGINT IDENTITY(1,1) NOT NULL,

    RefundNumber NVARCHAR(30) NOT NULL,

    RefundType TINYINT NOT NULL,

    SalesContractId BIGINT NULL,
    RentalContractId BIGINT NULL,
    RentalDepositSettlementId BIGINT NULL,

    PersonId BIGINT NOT NULL,

    RefundDate DATE NOT NULL,

    PersonNameSnapshot NVARCHAR(150) NOT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    Reason NVARCHAR(500) NULL,

    Notes NVARCHAR(500) NULL,

    CONSTRAINT PK_CustomerRefunds
        PRIMARY KEY CLUSTERED (CustomerRefundId),

    CONSTRAINT UQ_CustomerRefunds_RefundNumber
        UNIQUE (RefundNumber),

    CONSTRAINT FK_CustomerRefunds_SalesContracts
        FOREIGN KEY (SalesContractId)
        REFERENCES dbo.SalesContracts (SalesContractId),

    CONSTRAINT FK_CustomerRefunds_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts (RentalContractId),

    CONSTRAINT FK_CustomerRefunds_DepositSettlements
        FOREIGN KEY (RentalDepositSettlementId)
        REFERENCES dbo.RentalDepositSettlements
            (RentalDepositSettlementId),

    CONSTRAINT FK_CustomerRefunds_People
        FOREIGN KEY (PersonId)
        REFERENCES dbo.People (PersonId),

    CONSTRAINT CK_CustomerRefunds_Type
        CHECK (RefundType IN (1, 2, 3)),

    CONSTRAINT CK_CustomerRefunds_Amount
        CHECK (Amount > 0),

    CONSTRAINT CK_CustomerRefunds_OneParent
        CHECK
        (
            (CASE WHEN SalesContractId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN RentalContractId IS NOT NULL THEN 1 ELSE 0 END) +
            (CASE WHEN RentalDepositSettlementId IS NOT NULL THEN 1 ELSE 0 END)
            = 1
        ),

    CONSTRAINT CK_CustomerRefunds_TypeParent
        CHECK
        (
            (RefundType = 1 AND SalesContractId IS NOT NULL)
            OR
            (RefundType = 2 AND RentalContractId IS NOT NULL)
            OR
            (RefundType = 3 AND RentalDepositSettlementId IS NOT NULL)
        )
);
GO

CREATE INDEX IX_CustomerRefunds_Person_Date
ON dbo.CustomerRefunds (PersonId, RefundDate);
GO


/* =========================================================
   6. ExpenseCategories
   Admin-only management.
   ========================================================= */

CREATE TABLE dbo.ExpenseCategories
(
    ExpenseCategoryId INT IDENTITY(1,1) NOT NULL,

    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_ExpenseCategories_IsActive DEFAULT (1),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_ExpenseCategories_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_ExpenseCategories
        PRIMARY KEY CLUSTERED (ExpenseCategoryId),

    CONSTRAINT CK_ExpenseCategories_Name
        CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);
GO

CREATE UNIQUE INDEX UX_ExpenseCategories_Name
ON dbo.ExpenseCategories (Name);
GO


/* =========================================================
   7. Expenses
   ========================================================= */

CREATE TABLE dbo.Expenses
(
    ExpenseId BIGINT IDENTITY(1,1) NOT NULL,

    ExpenseNumber NVARCHAR(30) NOT NULL,

    ExpenseDate DATE NOT NULL,

    ExpenseCategoryId INT NOT NULL,

    BuildingId BIGINT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    Description NVARCHAR(1000) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Expenses_CreatedAt DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_Expenses
        PRIMARY KEY CLUSTERED (ExpenseId),

    CONSTRAINT UQ_Expenses_ExpenseNumber
        UNIQUE (ExpenseNumber),

    CONSTRAINT FK_Expenses_Categories
        FOREIGN KEY (ExpenseCategoryId)
        REFERENCES dbo.ExpenseCategories (ExpenseCategoryId),

    CONSTRAINT FK_Expenses_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings (BuildingId),

    CONSTRAINT FK_Expenses_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_Expenses_Amount
        CHECK (Amount > 0),

    CONSTRAINT CK_Expenses_Description
        CHECK (LEN(LTRIM(RTRIM(Description))) > 0)
);
GO

CREATE INDEX IX_Expenses_Date
ON dbo.Expenses (ExpenseDate);
GO

CREATE INDEX IX_Expenses_Building_Date
ON dbo.Expenses (BuildingId, ExpenseDate);
GO

CREATE INDEX IX_Expenses_Category
ON dbo.Expenses (ExpenseCategoryId);
GO


/* =========================================================
   8. OtherIncomeCategories
   Admin-only management.
   ========================================================= */

CREATE TABLE dbo.OtherIncomeCategories
(
    IncomeCategoryId INT IDENTITY(1,1) NOT NULL,

    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_OtherIncomeCategories_IsActive DEFAULT (1),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_OtherIncomeCategories_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_OtherIncomeCategories
        PRIMARY KEY CLUSTERED (IncomeCategoryId),

    CONSTRAINT CK_OtherIncomeCategories_Name
        CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);
GO

CREATE UNIQUE INDEX UX_OtherIncomeCategories_Name
ON dbo.OtherIncomeCategories (Name);
GO


/* =========================================================
   9. OtherIncomes
   ========================================================= */

CREATE TABLE dbo.OtherIncomes
(
    OtherIncomeId BIGINT IDENTITY(1,1) NOT NULL,

    IncomeNumber NVARCHAR(30) NOT NULL,

    IncomeDate DATE NOT NULL,

    IncomeCategoryId INT NOT NULL,

    BuildingId BIGINT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    Description NVARCHAR(1000) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_OtherIncomes_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_OtherIncomes
        PRIMARY KEY CLUSTERED (OtherIncomeId),

    CONSTRAINT UQ_OtherIncomes_IncomeNumber
        UNIQUE (IncomeNumber),

    CONSTRAINT FK_OtherIncomes_Categories
        FOREIGN KEY (IncomeCategoryId)
        REFERENCES dbo.OtherIncomeCategories (IncomeCategoryId),

    CONSTRAINT FK_OtherIncomes_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings (BuildingId),

    CONSTRAINT FK_OtherIncomes_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_OtherIncomes_Amount
        CHECK (Amount > 0),

    CONSTRAINT CK_OtherIncomes_Description
        CHECK (LEN(LTRIM(RTRIM(Description))) > 0)
);
GO

CREATE INDEX IX_OtherIncomes_Date
ON dbo.OtherIncomes (IncomeDate);
GO

CREATE INDEX IX_OtherIncomes_Building_Date
ON dbo.OtherIncomes (BuildingId, IncomeDate);
GO


/* =========================================================
   10. CashTransactions
   Unified cash ledger.

   Direction:
   1 = Cash In
   2 = Cash Out

   SourceType:
   1 = Receipt
   2 = Expense
   3 = Other Income
   4 = Customer Refund
   5 = Financial Reversal
   6 = Supplier Payment (reserved)
   7 = Purchase Return Refund (reserved)
   ========================================================= */

CREATE TABLE dbo.CashTransactions
(
    CashTransactionId BIGINT IDENTITY(1,1) NOT NULL,

    TransactionDate DATE NOT NULL,

    Direction TINYINT NOT NULL,

    SourceType TINYINT NOT NULL,
    SourceDocumentId BIGINT NOT NULL,
    SourceDocumentNumber NVARCHAR(40) NOT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_CashTransactions_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_CashTransactions
        PRIMARY KEY CLUSTERED (CashTransactionId),

    CONSTRAINT CK_CashTransactions_Direction
        CHECK (Direction IN (1, 2)),

    CONSTRAINT CK_CashTransactions_SourceType
        CHECK (SourceType IN (1, 2, 3, 4, 5, 6, 7)),

    CONSTRAINT CK_CashTransactions_Amount
        CHECK (Amount > 0)
);
GO

CREATE UNIQUE INDEX UX_CashTransactions_Source
ON dbo.CashTransactions (SourceType, SourceDocumentId);
GO

CREATE INDEX IX_CashTransactions_Date
ON dbo.CashTransactions (TransactionDate);
GO

CREATE INDEX IX_CashTransactions_Direction_Date
ON dbo.CashTransactions (Direction, TransactionDate);
GO


/* =========================================================
   End of Script 04
   ========================================================= */
