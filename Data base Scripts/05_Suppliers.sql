
/* =========================================================
   RealEstateManagementDb
   Script 05 - Suppliers & Purchases
   SQL Server

   Requires:
   01_Core.sql
   02_RealEstate.sql
   03_Contracts.sql
   04_Financial.sql
   ========================================================= */

USE [RealEstateManagementDb];
GO

/* =========================================================
   1. Suppliers
   ========================================================= */

CREATE TABLE dbo.Suppliers
(
    SupplierId BIGINT IDENTITY(1,1) NOT NULL,

    SupplierName NVARCHAR(200) NOT NULL,

    Phone NVARCHAR(30) NULL,
    AlternatePhone NVARCHAR(30) NULL,

    Address NVARCHAR(500) NULL,
    TaxNumber NVARCHAR(50) NULL,

    Notes NVARCHAR(1000) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_Suppliers_IsActive DEFAULT (1),

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Suppliers_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Suppliers_CreatedAt DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,

    CONSTRAINT PK_Suppliers
        PRIMARY KEY CLUSTERED (SupplierId),

    CONSTRAINT FK_Suppliers_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT FK_Suppliers_ModifiedBy
        FOREIGN KEY (ModifiedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_Suppliers_Name
        CHECK (LEN(LTRIM(RTRIM(SupplierName))) > 0)
);
GO

CREATE INDEX IX_Suppliers_Name
ON dbo.Suppliers (SupplierName)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Suppliers_Phone
ON dbo.Suppliers (Phone)
WHERE Phone IS NOT NULL
  AND IsDeleted = 0;
GO


/* =========================================================
   2. PurchaseInvoices
   ========================================================= */

CREATE TABLE dbo.PurchaseInvoices
(
    PurchaseInvoiceId BIGINT IDENTITY(1,1) NOT NULL,

    InvoiceNumber NVARCHAR(30) NOT NULL,
    SupplierInvoiceNumber NVARCHAR(50) NULL,

    InvoiceDate DATE NOT NULL,

    SupplierId BIGINT NOT NULL,

    SupplierNameSnapshot NVARCHAR(200) NOT NULL,

    SubTotal DECIMAL(18,2) NOT NULL,
    DiscountAmount DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_PurchaseInvoices_Discount DEFAULT (0),

    AdditionalCosts DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_PurchaseInvoices_AdditionalCosts DEFAULT (0),

    TotalAmount DECIMAL(18,2) NOT NULL,

    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_PurchaseInvoices_CreatedAt DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_PurchaseInvoices
        PRIMARY KEY CLUSTERED (PurchaseInvoiceId),

    CONSTRAINT UQ_PurchaseInvoices_InvoiceNumber
        UNIQUE (InvoiceNumber),

    CONSTRAINT FK_PurchaseInvoices_Suppliers
        FOREIGN KEY (SupplierId)
        REFERENCES dbo.Suppliers (SupplierId),

    CONSTRAINT FK_PurchaseInvoices_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_PurchaseInvoices_Amounts
        CHECK (
            SubTotal > 0
            AND DiscountAmount >= 0
            AND AdditionalCosts >= 0
            AND TotalAmount > 0
            AND DiscountAmount <= SubTotal
        )
);
GO

/* Prevent duplicate supplier invoice numbers when provided. */

CREATE UNIQUE INDEX UX_PurchaseInvoices_SupplierInvoice
ON dbo.PurchaseInvoices (SupplierId, SupplierInvoiceNumber)
WHERE SupplierInvoiceNumber IS NOT NULL;
GO

CREATE INDEX IX_PurchaseInvoices_Supplier_Date
ON dbo.PurchaseInvoices (SupplierId, InvoiceDate);
GO

CREATE INDEX IX_PurchaseInvoices_Date
ON dbo.PurchaseInvoices (InvoiceDate);
GO


/* =========================================================
   3. PurchaseInvoiceItems
   ========================================================= */

CREATE TABLE dbo.PurchaseInvoiceItems
(
    PurchaseInvoiceItemId BIGINT IDENTITY(1,1) NOT NULL,

    PurchaseInvoiceId BIGINT NOT NULL,
    ItemId BIGINT NOT NULL,

    ItemNameSnapshot NVARCHAR(200) NOT NULL,

    Quantity DECIMAL(18,3) NOT NULL,

    UnitCost DECIMAL(18,4) NOT NULL,

    DiscountAmount DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_PurchaseInvoiceItems_Discount DEFAULT (0),

    LineTotal DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_PurchaseInvoiceItems
        PRIMARY KEY CLUSTERED (PurchaseInvoiceItemId),

    CONSTRAINT FK_PurchaseInvoiceItems_Invoices
        FOREIGN KEY (PurchaseInvoiceId)
        REFERENCES dbo.PurchaseInvoices (PurchaseInvoiceId),

    CONSTRAINT FK_PurchaseInvoiceItems_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items (ItemId),

    CONSTRAINT CK_PurchaseInvoiceItems_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_PurchaseInvoiceItems_UnitCost
        CHECK (UnitCost > 0),

    CONSTRAINT CK_PurchaseInvoiceItems_Discount
        CHECK (DiscountAmount >= 0),

    CONSTRAINT CK_PurchaseInvoiceItems_LineTotal
        CHECK (LineTotal > 0)
);
GO

CREATE INDEX IX_PurchaseInvoiceItems_Invoice
ON dbo.PurchaseInvoiceItems (PurchaseInvoiceId);
GO

CREATE INDEX IX_PurchaseInvoiceItems_Item
ON dbo.PurchaseInvoiceItems (ItemId);
GO


/* =========================================================
   4. SupplierPayments
   ========================================================= */

CREATE TABLE dbo.SupplierPayments
(
    SupplierPaymentId BIGINT IDENTITY(1,1) NOT NULL,

    PaymentNumber NVARCHAR(30) NOT NULL,

    SupplierId BIGINT NOT NULL,

    PaymentDate DATE NOT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    Notes NVARCHAR(500) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_SupplierPayments_CreatedAt DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_SupplierPayments
        PRIMARY KEY CLUSTERED (SupplierPaymentId),

    CONSTRAINT UQ_SupplierPayments_PaymentNumber
        UNIQUE (PaymentNumber),

    CONSTRAINT FK_SupplierPayments_Suppliers
        FOREIGN KEY (SupplierId)
        REFERENCES dbo.Suppliers (SupplierId),

    CONSTRAINT FK_SupplierPayments_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_SupplierPayments_Amount
        CHECK (Amount > 0)
);
GO

CREATE INDEX IX_SupplierPayments_Supplier_Date
ON dbo.SupplierPayments (SupplierId, PaymentDate);
GO


/* =========================================================
   5. SupplierPaymentAllocations
   ========================================================= */

CREATE TABLE dbo.SupplierPaymentAllocations
(
    SupplierPaymentAllocationId BIGINT IDENTITY(1,1) NOT NULL,

    SupplierPaymentId BIGINT NOT NULL,
    PurchaseInvoiceId BIGINT NOT NULL,

    AllocatedAmount DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_SupplierPaymentAllocations
        PRIMARY KEY CLUSTERED (SupplierPaymentAllocationId),

    CONSTRAINT FK_SupplierPaymentAllocations_Payments
        FOREIGN KEY (SupplierPaymentId)
        REFERENCES dbo.SupplierPayments (SupplierPaymentId),

    CONSTRAINT FK_SupplierPaymentAllocations_Invoices
        FOREIGN KEY (PurchaseInvoiceId)
        REFERENCES dbo.PurchaseInvoices (PurchaseInvoiceId),

    CONSTRAINT UQ_SupplierPaymentAllocations
        UNIQUE (SupplierPaymentId, PurchaseInvoiceId),

    CONSTRAINT CK_SupplierPaymentAllocations_Amount
        CHECK (AllocatedAmount > 0)
);
GO

CREATE INDEX IX_SupplierPaymentAllocations_Invoice
ON dbo.SupplierPaymentAllocations (PurchaseInvoiceId);
GO


/* =========================================================
   6. PurchaseReturns
   ========================================================= */

CREATE TABLE dbo.PurchaseReturns
(
    PurchaseReturnId BIGINT IDENTITY(1,1) NOT NULL,

    ReturnNumber NVARCHAR(30) NOT NULL,

    PurchaseInvoiceId BIGINT NOT NULL,
    SupplierId BIGINT NOT NULL,

    ReturnDate DATE NOT NULL,

    TotalAmount DECIMAL(18,2) NOT NULL,

    Notes NVARCHAR(500) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_PurchaseReturns_CreatedAt DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_PurchaseReturns
        PRIMARY KEY CLUSTERED (PurchaseReturnId),

    CONSTRAINT UQ_PurchaseReturns_ReturnNumber
        UNIQUE (ReturnNumber),

    CONSTRAINT FK_PurchaseReturns_Invoices
        FOREIGN KEY (PurchaseInvoiceId)
        REFERENCES dbo.PurchaseInvoices (PurchaseInvoiceId),

    CONSTRAINT FK_PurchaseReturns_Suppliers
        FOREIGN KEY (SupplierId)
        REFERENCES dbo.Suppliers (SupplierId),

    CONSTRAINT FK_PurchaseReturns_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_PurchaseReturns_TotalAmount
        CHECK (TotalAmount > 0)
);
GO

CREATE INDEX IX_PurchaseReturns_Invoice
ON dbo.PurchaseReturns (PurchaseInvoiceId);
GO

CREATE INDEX IX_PurchaseReturns_Supplier_Date
ON dbo.PurchaseReturns (SupplierId, ReturnDate);
GO


/* =========================================================
   7. PurchaseReturnItems
   ========================================================= */

CREATE TABLE dbo.PurchaseReturnItems
(
    PurchaseReturnItemId BIGINT IDENTITY(1,1) NOT NULL,

    PurchaseReturnId BIGINT NOT NULL,

    PurchaseInvoiceItemId BIGINT NOT NULL,

    ItemId BIGINT NOT NULL,

    Quantity DECIMAL(18,3) NOT NULL,

    UnitCost DECIMAL(18,4) NOT NULL,

    LineTotal DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_PurchaseReturnItems
        PRIMARY KEY CLUSTERED (PurchaseReturnItemId),

    CONSTRAINT FK_PurchaseReturnItems_Returns
        FOREIGN KEY (PurchaseReturnId)
        REFERENCES dbo.PurchaseReturns (PurchaseReturnId),

    CONSTRAINT FK_PurchaseReturnItems_InvoiceItems
        FOREIGN KEY (PurchaseInvoiceItemId)
        REFERENCES dbo.PurchaseInvoiceItems (PurchaseInvoiceItemId),

    CONSTRAINT FK_PurchaseReturnItems_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items (ItemId),

    CONSTRAINT CK_PurchaseReturnItems_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_PurchaseReturnItems_UnitCost
        CHECK (UnitCost > 0),

    CONSTRAINT CK_PurchaseReturnItems_LineTotal
        CHECK (LineTotal > 0)
);
GO

CREATE INDEX IX_PurchaseReturnItems_Return
ON dbo.PurchaseReturnItems (PurchaseReturnId);
GO

CREATE INDEX IX_PurchaseReturnItems_InvoiceItem
ON dbo.PurchaseReturnItems (PurchaseInvoiceItemId);
GO


/* =========================================================
   8. SupplierPayments -> CashTransactions
   Add a unique relationship to the cash ledger.

   CashTransactions SourceType:
   6 = Supplier Payment
   ========================================================= */

-- No direct FK because CashTransactions uses a generic
-- source reference. The service layer creates both records
-- in one SQL transaction.

GO

/* =========================================================
   End of Script 05
   ========================================================= */
