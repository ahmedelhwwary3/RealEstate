
/* =========================================================
   Real Estate Management System
   Database V3 - Script 03
   Suppliers, Inventory & System
   Requires: Script 01 and Script 02
   ========================================================= */

USE RealEstateManagementDb;
GO

/* =========================================================
   1. SUPPLIERS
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

    IsActive BIT NOT NULL DEFAULT (1),
    IsDeleted BIT NOT NULL DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Suppliers
        PRIMARY KEY CLUSTERED (SupplierId),

    CONSTRAINT FK_Suppliers_CreatedBy
        FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_Suppliers_ModifiedBy
        FOREIGN KEY (ModifiedBy) REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_Suppliers_Name
        CHECK (LEN(LTRIM(RTRIM(SupplierName))) > 0)
);
GO

CREATE INDEX IX_Suppliers_Name
ON dbo.Suppliers(SupplierName)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Suppliers_Phone
ON dbo.Suppliers(Phone)
WHERE IsDeleted = 0 AND Phone IS NOT NULL;
GO


/* =========================================================
   2. ITEM CATEGORIES
   ========================================================= */

CREATE TABLE dbo.ItemCategories
(
    ItemCategoryId INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,
    IsActive BIT NOT NULL DEFAULT (1),

    CONSTRAINT PK_ItemCategories
        PRIMARY KEY CLUSTERED (ItemCategoryId)
);
GO

CREATE UNIQUE INDEX UX_ItemCategories_Name
ON dbo.ItemCategories(CategoryName);
GO


/* =========================================================
   3. UNITS OF MEASURE
   ========================================================= */

CREATE TABLE dbo.UnitsOfMeasure
(
    UnitId INT IDENTITY(1,1) NOT NULL,
    UnitName NVARCHAR(50) NOT NULL,
    UnitSymbol NVARCHAR(20) NULL,

    CONSTRAINT PK_UnitsOfMeasure
        PRIMARY KEY CLUSTERED (UnitId)
);
GO

CREATE UNIQUE INDEX UX_UnitsOfMeasure_Name
ON dbo.UnitsOfMeasure(UnitName);
GO


/* =========================================================
   4. ITEMS
   ========================================================= */

CREATE TABLE dbo.Items
(
    ItemId BIGINT IDENTITY(1,1) NOT NULL,

    ItemName NVARCHAR(200) NOT NULL,
    ItemCategoryId INT NOT NULL,
    UnitId INT NOT NULL,

    Description NVARCHAR(500) NULL,
    Barcode NVARCHAR(100) NULL,

    MinimumStock DECIMAL(18,3) NOT NULL DEFAULT (0),

    IsActive BIT NOT NULL DEFAULT (1),
    IsDeleted BIT NOT NULL DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Items
        PRIMARY KEY CLUSTERED (ItemId),

    CONSTRAINT FK_Items_Categories
        FOREIGN KEY (ItemCategoryId)
        REFERENCES dbo.ItemCategories(ItemCategoryId),

    CONSTRAINT FK_Items_Units
        FOREIGN KEY (UnitId)
        REFERENCES dbo.UnitsOfMeasure(UnitId),

    CONSTRAINT FK_Items_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_Items_ModifiedBy
        FOREIGN KEY (ModifiedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_Items_MinimumStock
        CHECK (MinimumStock >= 0),

    CONSTRAINT CK_Items_Name
        CHECK (LEN(LTRIM(RTRIM(ItemName))) > 0)
);
GO

CREATE UNIQUE INDEX UX_Items_Barcode
ON dbo.Items(Barcode)
WHERE Barcode IS NOT NULL AND IsDeleted = 0;
GO

CREATE INDEX IX_Items_Name
ON dbo.Items(ItemName)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Items_Category
ON dbo.Items(ItemCategoryId)
WHERE IsDeleted = 0;
GO


/* =========================================================
   5. ITEM STOCK BALANCES
   ========================================================= */

CREATE TABLE dbo.ItemStockBalances
(
    ItemId BIGINT NOT NULL,

    QuantityOnHand DECIMAL(18,3) NOT NULL DEFAULT (0),
    AverageUnitCost DECIMAL(18,4) NOT NULL DEFAULT (0),

    LastUpdatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_ItemStockBalances
        PRIMARY KEY CLUSTERED (ItemId),

    CONSTRAINT FK_ItemStockBalances_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items(ItemId),

    CONSTRAINT CK_ItemStockBalances_Quantity
        CHECK (QuantityOnHand >= 0),

    CONSTRAINT CK_ItemStockBalances_AverageCost
        CHECK (AverageUnitCost >= 0)
);
GO


/* =========================================================
   6. PURCHASE INVOICES
   ========================================================= */

CREATE TABLE dbo.PurchaseInvoices
(
    PurchaseInvoiceId BIGINT IDENTITY(1,1) NOT NULL,
    InvoiceNumber NVARCHAR(40) NOT NULL,
    SupplierInvoiceNumber NVARCHAR(100) NULL,

    InvoiceDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    SupplierId BIGINT NOT NULL,
    SupplierNameSnapshot NVARCHAR(200) NOT NULL,

    SubTotal DECIMAL(18,2) NOT NULL,
    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT (0),
    AdditionalCosts DECIMAL(18,2) NOT NULL DEFAULT (0),
    TotalAmount DECIMAL(18,2) NOT NULL,

    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_PurchaseInvoices
        PRIMARY KEY CLUSTERED (PurchaseInvoiceId),

    CONSTRAINT UQ_PurchaseInvoices_Number
        UNIQUE (InvoiceNumber),

    CONSTRAINT FK_PurchaseInvoices_Suppliers
        FOREIGN KEY (SupplierId)
        REFERENCES dbo.Suppliers(SupplierId),

    CONSTRAINT FK_PurchaseInvoices_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_PurchaseInvoices_Amounts
        CHECK
        (
            SubTotal >= 0
            AND DiscountAmount >= 0
            AND AdditionalCosts >= 0
            AND TotalAmount > 0
            AND DiscountAmount <= SubTotal
        ),

    CONSTRAINT UQ_PurchaseInvoices_Supplier_Invoice
        UNIQUE (SupplierId, PurchaseInvoiceId)
);
GO

CREATE UNIQUE INDEX UX_PurchaseInvoices_SupplierInvoiceNumber
ON dbo.PurchaseInvoices(SupplierId, SupplierInvoiceNumber)
WHERE SupplierInvoiceNumber IS NOT NULL;
GO

CREATE INDEX IX_PurchaseInvoices_Supplier_Date
ON dbo.PurchaseInvoices(SupplierId, InvoiceDate DESC);
GO


/* =========================================================
   7. PURCHASE INVOICE ITEMS
   ========================================================= */

CREATE TABLE dbo.PurchaseInvoiceItems
(
    PurchaseInvoiceItemId BIGINT IDENTITY(1,1) NOT NULL,

    PurchaseInvoiceId BIGINT NOT NULL,
    ItemId BIGINT NOT NULL,

    ItemNameSnapshot NVARCHAR(200) NOT NULL,

    Quantity DECIMAL(18,3) NOT NULL,
    UnitCost DECIMAL(18,4) NOT NULL,
    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT (0),
    LineTotal DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_PurchaseInvoiceItems
        PRIMARY KEY CLUSTERED (PurchaseInvoiceItemId),

    CONSTRAINT FK_PurchaseInvoiceItems_Invoices
        FOREIGN KEY (PurchaseInvoiceId)
        REFERENCES dbo.PurchaseInvoices(PurchaseInvoiceId),

    CONSTRAINT FK_PurchaseInvoiceItems_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items(ItemId),

    CONSTRAINT UQ_PurchaseInvoiceItems_Invoice_Item
        UNIQUE (PurchaseInvoiceId, ItemId),

    CONSTRAINT UQ_PurchaseInvoiceItems_Invoice_Line
        UNIQUE (PurchaseInvoiceId, PurchaseInvoiceItemId),

    CONSTRAINT CK_PurchaseInvoiceItems_Amounts
        CHECK
        (
            Quantity > 0
            AND UnitCost >= 0
            AND DiscountAmount >= 0
            AND LineTotal >= 0
        )
);
GO

CREATE INDEX IX_PurchaseInvoiceItems_Item
ON dbo.PurchaseInvoiceItems(ItemId);
GO


/* =========================================================
   8. SUPPLIER PAYMENTS
   ========================================================= */

CREATE TABLE dbo.SupplierPayments
(
    SupplierPaymentId BIGINT IDENTITY(1,1) NOT NULL,
    PaymentNumber NVARCHAR(40) NOT NULL,

    SupplierId BIGINT NOT NULL,
    PaymentDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    Amount DECIMAL(18,2) NOT NULL,
    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_SupplierPayments
        PRIMARY KEY CLUSTERED (SupplierPaymentId),

    CONSTRAINT UQ_SupplierPayments_Number
        UNIQUE (PaymentNumber),

    CONSTRAINT FK_SupplierPayments_Suppliers
        FOREIGN KEY (SupplierId)
        REFERENCES dbo.Suppliers(SupplierId),

    CONSTRAINT FK_SupplierPayments_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT UQ_SupplierPayments_Supplier_Payment
        UNIQUE (SupplierId, SupplierPaymentId),

    CONSTRAINT CK_SupplierPayments_Amount
        CHECK (Amount > 0)
);
GO

CREATE INDEX IX_SupplierPayments_Supplier_Date
ON dbo.SupplierPayments(SupplierId, PaymentDate DESC);
GO


/* =========================================================
   9. SUPPLIER PAYMENT ALLOCATIONS
   ========================================================= */

CREATE TABLE dbo.SupplierPaymentAllocations
(
    SupplierPaymentAllocationId BIGINT IDENTITY(1,1) NOT NULL,

    SupplierPaymentId BIGINT NOT NULL,
    PurchaseInvoiceId BIGINT NOT NULL,
    SupplierId BIGINT NOT NULL,

    AllocatedAmount DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_SupplierPaymentAllocations
        PRIMARY KEY CLUSTERED (SupplierPaymentAllocationId),

    CONSTRAINT FK_SupplierPaymentAllocations_Payment
        FOREIGN KEY (SupplierId, SupplierPaymentId)
        REFERENCES dbo.SupplierPayments(SupplierId, SupplierPaymentId),

    CONSTRAINT FK_SupplierPaymentAllocations_Invoice
        FOREIGN KEY (SupplierId, PurchaseInvoiceId)
        REFERENCES dbo.PurchaseInvoices(SupplierId, PurchaseInvoiceId),

    CONSTRAINT UQ_SupplierPaymentAllocations_Payment_Invoice
        UNIQUE (SupplierPaymentId, PurchaseInvoiceId),

    CONSTRAINT CK_SupplierPaymentAllocations_Amount
        CHECK (AllocatedAmount > 0)
);
GO

CREATE INDEX IX_SupplierPaymentAllocations_Invoice
ON dbo.SupplierPaymentAllocations(PurchaseInvoiceId);
GO


/* =========================================================
   10. PURCHASE RETURNS
   ========================================================= */

CREATE TABLE dbo.PurchaseReturns
(
    PurchaseReturnId BIGINT IDENTITY(1,1) NOT NULL,
    ReturnNumber NVARCHAR(40) NOT NULL,

    PurchaseInvoiceId BIGINT NOT NULL,
    SupplierId BIGINT NOT NULL,

    ReturnDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    TotalAmount DECIMAL(18,2) NOT NULL,

    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_PurchaseReturns
        PRIMARY KEY CLUSTERED (PurchaseReturnId),

    CONSTRAINT UQ_PurchaseReturns_Number
        UNIQUE (ReturnNumber),

    CONSTRAINT FK_PurchaseReturns_InvoiceSupplier
        FOREIGN KEY (SupplierId, PurchaseInvoiceId)
        REFERENCES dbo.PurchaseInvoices(SupplierId, PurchaseInvoiceId),

    CONSTRAINT FK_PurchaseReturns_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_PurchaseReturns_Amount
        CHECK (TotalAmount > 0)
);
GO

CREATE INDEX IX_PurchaseReturns_Invoice
ON dbo.PurchaseReturns(PurchaseInvoiceId);
GO


/* =========================================================
   11. PURCHASE RETURN ITEMS
   ========================================================= */

CREATE TABLE dbo.PurchaseReturnItems
(
    PurchaseReturnItemId BIGINT IDENTITY(1,1) NOT NULL,

    PurchaseReturnId BIGINT NOT NULL,
    PurchaseInvoiceId BIGINT NOT NULL,

    PurchaseInvoiceItemId BIGINT NOT NULL,
    ItemId BIGINT NOT NULL,

    Quantity DECIMAL(18,3) NOT NULL,
    UnitCost DECIMAL(18,4) NOT NULL,
    LineTotal DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_PurchaseReturnItems
        PRIMARY KEY CLUSTERED (PurchaseReturnItemId),

    CONSTRAINT FK_PurchaseReturnItems_Return
        FOREIGN KEY (PurchaseReturnId)
        REFERENCES dbo.PurchaseReturns(PurchaseReturnId),

    CONSTRAINT FK_PurchaseReturnItems_InvoiceLine
        FOREIGN KEY (PurchaseInvoiceId, PurchaseInvoiceItemId)
        REFERENCES dbo.PurchaseInvoiceItems(PurchaseInvoiceId, PurchaseInvoiceItemId),

    CONSTRAINT FK_PurchaseReturnItems_Item
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items(ItemId),

    CONSTRAINT UQ_PurchaseReturnItems_Return_InvoiceItem
        UNIQUE (PurchaseReturnId, PurchaseInvoiceItemId),

    CONSTRAINT CK_PurchaseReturnItems_Amounts
        CHECK
        (
            Quantity > 0
            AND UnitCost >= 0
            AND LineTotal >= 0
        )
);
GO

CREATE INDEX IX_PurchaseReturnItems_Item
ON dbo.PurchaseReturnItems(ItemId);
GO


/* =========================================================
   12. INVENTORY MOVEMENTS
   ========================================================= */

CREATE TABLE dbo.InventoryMovements
(
    InventoryMovementId BIGINT IDENTITY(1,1) NOT NULL,

    ItemId BIGINT NOT NULL,

    MovementType TINYINT NOT NULL,
    -- 1 Purchase In
    -- 2 Purchase Return Out
    -- 3 Material Issue Out
    -- 4 Reversal

    ReferenceType TINYINT NOT NULL,
    -- 1 Purchase Invoice Item
    -- 2 Purchase Return Item
    -- 3 Material Issue Item
    -- 4 Reversal

    ReferenceId BIGINT NOT NULL,
    ReferenceNumber NVARCHAR(40) NOT NULL,

    MovementDate DATE NOT NULL,

    QuantityIn DECIMAL(18,3) NOT NULL DEFAULT (0),
    QuantityOut DECIMAL(18,3) NOT NULL DEFAULT (0),

    UnitCost DECIMAL(18,4) NOT NULL,
    TotalCost DECIMAL(18,2) NOT NULL,

    QuantityAfter DECIMAL(18,3) NOT NULL,
    AverageCostAfter DECIMAL(18,4) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_InventoryMovements
        PRIMARY KEY CLUSTERED (InventoryMovementId),

    CONSTRAINT FK_InventoryMovements_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items(ItemId),

    CONSTRAINT FK_InventoryMovements_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_InventoryMovements_Type
        CHECK (MovementType IN (1,2,3,4)),

    CONSTRAINT CK_InventoryMovements_Reference
        CHECK (ReferenceType IN (1,2,3,4)),

    CONSTRAINT CK_InventoryMovements_Quantity
        CHECK
        (
            (QuantityIn > 0 AND QuantityOut = 0)
            OR
            (QuantityOut > 0 AND QuantityIn = 0)
        ),

    CONSTRAINT CK_InventoryMovements_Cost
        CHECK
        (
            UnitCost >= 0
            AND TotalCost >= 0
            AND QuantityAfter >= 0
            AND AverageCostAfter >= 0
        )
);
GO

CREATE UNIQUE INDEX UX_InventoryMovements_Source
ON dbo.InventoryMovements(ReferenceType, ReferenceId);
GO

CREATE INDEX IX_InventoryMovements_Item_Date
ON dbo.InventoryMovements(ItemId, MovementDate DESC);
GO


/* =========================================================
   13. MATERIAL ISSUES
   ========================================================= */

CREATE TABLE dbo.MaterialIssues
(
    MaterialIssueId BIGINT IDENTITY(1,1) NOT NULL,
    IssueNumber NVARCHAR(40) NOT NULL,

    BuildingId BIGINT NOT NULL,
    IssueDate DATE NOT NULL DEFAULT (CONVERT(DATE, SYSDATETIME())),

    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_MaterialIssues
        PRIMARY KEY CLUSTERED (MaterialIssueId),

    CONSTRAINT UQ_MaterialIssues_Number
        UNIQUE (IssueNumber),

    CONSTRAINT FK_MaterialIssues_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings(BuildingId),

    CONSTRAINT FK_MaterialIssues_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId)
);
GO

CREATE INDEX IX_MaterialIssues_Building_Date
ON dbo.MaterialIssues(BuildingId, IssueDate DESC);
GO


/* =========================================================
   14. MATERIAL ISSUE ITEMS
   ========================================================= */

CREATE TABLE dbo.MaterialIssueItems
(
    MaterialIssueItemId BIGINT IDENTITY(1,1) NOT NULL,

    MaterialIssueId BIGINT NOT NULL,
    ItemId BIGINT NOT NULL,

    Quantity DECIMAL(18,3) NOT NULL,
    AverageUnitCost DECIMAL(18,4) NOT NULL,
    TotalCost DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_MaterialIssueItems
        PRIMARY KEY CLUSTERED (MaterialIssueItemId),

    CONSTRAINT FK_MaterialIssueItems_Issues
        FOREIGN KEY (MaterialIssueId)
        REFERENCES dbo.MaterialIssues(MaterialIssueId),

    CONSTRAINT FK_MaterialIssueItems_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items(ItemId),

    CONSTRAINT UQ_MaterialIssueItems_Issue_Item
        UNIQUE (MaterialIssueId, ItemId),

    CONSTRAINT CK_MaterialIssueItems_Amounts
        CHECK
        (
            Quantity > 0
            AND AverageUnitCost >= 0
            AND TotalCost >= 0
        )
);
GO

CREATE INDEX IX_MaterialIssueItems_Item
ON dbo.MaterialIssueItems(ItemId);
GO


/* =========================================================
   15. ATTACHMENTS
   ========================================================= */

CREATE TABLE dbo.Attachments
(
    AttachmentId BIGINT IDENTITY(1,1) NOT NULL,

    EntityType TINYINT NOT NULL,
    -- 1 Sale Contract
    -- 2 Rental Contract
    -- 3 Apartment Handover
    -- 4 Purchase Invoice
    -- 5 Purchase Return
    -- 6 Material Issue
    -- 7 Person
    -- 8 Building
    -- 9 Apartment
    -- 10 Supplier

    EntityId BIGINT NOT NULL,

    FileName NVARCHAR(260) NOT NULL,
    StoredFileName NVARCHAR(260) NOT NULL,
    FilePath NVARCHAR(1000) NOT NULL,
    FileExtension NVARCHAR(20) NULL,
    FileSizeBytes BIGINT NOT NULL,

    Description NVARCHAR(500) NULL,

    UploadedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),
    UploadedBy BIGINT NOT NULL,

    IsDeleted BIT NOT NULL DEFAULT (0),

    CONSTRAINT PK_Attachments
        PRIMARY KEY CLUSTERED (AttachmentId),

    CONSTRAINT FK_Attachments_Users
        FOREIGN KEY (UploadedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_Attachments_EntityType
        CHECK (EntityType BETWEEN 1 AND 10),

    CONSTRAINT CK_Attachments_FileSize
        CHECK (FileSizeBytes > 0)
);
GO

CREATE INDEX IX_Attachments_Entity
ON dbo.Attachments(EntityType, EntityId)
WHERE IsDeleted = 0;
GO


/* =========================================================
   16. ACTIVITY LOGS
   ========================================================= */

CREATE TABLE dbo.ActivityLogs
(
    ActivityLogId BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,

    ActionType TINYINT NOT NULL,
    -- 1 Login
    -- 2 Logout
    -- 3 Create
    -- 4 Update
    -- 5 Delete
    -- 6 Cancel
    -- 7 Reverse
    -- 8 Collect
    -- 9 Refund
    -- 10 Backup
    -- 11 Restore
    -- 12 Other

    EntityType NVARCHAR(50) NULL,
    EntityId BIGINT NULL,

    Description NVARCHAR(1000) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_ActivityLogs
        PRIMARY KEY CLUSTERED (ActivityLogId),

    CONSTRAINT FK_ActivityLogs_Users
        FOREIGN KEY (UserId)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_ActivityLogs_ActionType
        CHECK (ActionType BETWEEN 1 AND 12)
);
GO

CREATE INDEX IX_ActivityLogs_User_Date
ON dbo.ActivityLogs(UserId, CreatedAt DESC);
GO

CREATE INDEX IX_ActivityLogs_Entity
ON dbo.ActivityLogs(EntityType, EntityId, CreatedAt DESC);
GO


/* =========================================================
   17. BACKUP HISTORY
   ========================================================= */

CREATE TABLE dbo.BackupHistory
(
    BackupHistoryId BIGINT IDENTITY(1,1) NOT NULL,

    BackupType TINYINT NOT NULL,
    -- 1 Automatic
    -- 2 Manual

    StartedAt DATETIME2(0) NOT NULL,
    CompletedAt DATETIME2(0) NULL,

    HostBackupPath NVARCHAR(1000) NULL,
    ClientBackupPath NVARCHAR(1000) NULL,

    HostStatus TINYINT NOT NULL DEFAULT (1),
    ClientStatus TINYINT NOT NULL DEFAULT (1),
    -- 1 Pending
    -- 2 Success
    -- 3 Failed
    -- 4 Partial Success

    BackupSizeBytes BIGINT NULL,
    ErrorMessage NVARCHAR(2000) NULL,

    CONSTRAINT PK_BackupHistory
        PRIMARY KEY CLUSTERED (BackupHistoryId),

    CONSTRAINT CK_BackupHistory_Type
        CHECK (BackupType IN (1,2)),

    CONSTRAINT CK_BackupHistory_HostStatus
        CHECK (HostStatus IN (1,2,3,4)),

    CONSTRAINT CK_BackupHistory_ClientStatus
        CHECK (ClientStatus IN (1,2,3,4)),

    CONSTRAINT CK_BackupHistory_Size
        CHECK (BackupSizeBytes IS NULL OR BackupSizeBytes >= 0),

    CONSTRAINT CK_BackupHistory_Dates
        CHECK (CompletedAt IS NULL OR CompletedAt >= StartedAt)
);
GO

CREATE INDEX IX_BackupHistory_StartedAt
ON dbo.BackupHistory(StartedAt DESC);
GO


/* =========================================================
   18. INITIAL DATA
   ========================================================= */

INSERT INTO dbo.ItemCategories(CategoryName, Description)
VALUES
(N'أسمنت', N'الأسمنت بأنواعه'),
(N'حديد', N'حديد التسليح والمنتجات الحديدية'),
(N'طوب ومباني', N'الطوب ومستلزمات البناء'),
(N'جبس ومحارة', N'الجبس ومواد المحارة'),
(N'سباكة', N'مستلزمات السباكة'),
(N'كهرباء', N'مستلزمات الكهرباء'),
(N'دهانات', N'الدهانات ومستلزماتها'),
(N'أدوات ومعدات', N'الأدوات والمعدات'),
(N'أخرى', N'أصناف متنوعة');
GO

INSERT INTO dbo.UnitsOfMeasure(UnitName, UnitSymbol)
VALUES
(N'قطعة', N'قطعة'),
(N'شيكارة', N'شيكارة'),
(N'طن', N'طن'),
(N'كيلوجرام', N'كجم'),
(N'متر', N'م'),
(N'متر مربع', N'م²'),
(N'متر مكعب', N'م³'),
(N'لتر', N'لتر'),
(N'كرتونة', N'كرتونة');
GO

INSERT INTO dbo.ExpenseCategories(CategoryName, Description)
VALUES
(N'أجور وعمالة', N'أجور العمال والمقاولين'),
(N'نقل ومواصلات', N'تكاليف النقل والمواصلات'),
(N'معدات وصيانة', N'شراء وصيانة المعدات'),
(N'كهرباء ومياه', N'فواتير الكهرباء والمياه'),
(N'رسوم وتراخيص', N'الرسوم الحكومية والتراخيص'),
(N'مصروفات إدارية', N'المصروفات الإدارية والتشغيلية'),
(N'أخرى', N'مصروفات متنوعة');
GO

INSERT INTO dbo.OtherIncomeCategories(CategoryName, Description)
VALUES
(N'إيرادات متنوعة', N'إيرادات أخرى'),
(N'تعويضات', N'مبالغ التعويضات'),
(N'أخرى', N'إيرادات متنوعة أخرى');
GO

INSERT INTO dbo.FinishingTypes(Name, Description)
VALUES
(N'بدون تشطيب', N'الوحدة بدون أعمال تشطيب'),
(N'نصف تشطيب', N'الوحدة نصف تشطيب'),
(N'تشطيب كامل', N'الوحدة كاملة التشطيب'),
(N'سوبر لوكس', N'تشطيب سوبر لوكس');
GO


/* =========================================================
   19. DOCUMENT SEQUENCE INITIALIZATION
   ========================================================= */

DECLARE @CurrentYear SMALLINT = YEAR(GETDATE());

INSERT INTO dbo.DocumentSequences
(
    DocumentType,
    SequenceYear,
    LastNumber
)
VALUES
(N'SALE', @CurrentYear, 0),
(N'RENT', @CurrentYear, 0),
(N'RCS', @CurrentYear, 0),
(N'RCP', @CurrentYear, 0),
(N'RRE', @CurrentYear, 0),
(N'RSD', @CurrentYear, 0),
(N'REFUND', @CurrentYear, 0),
(N'EXP', @CurrentYear, 0),
(N'OINC', @CurrentYear, 0),
(N'PUR', @CurrentYear, 0),
(N'PRET', @CurrentYear, 0),
(N'SPAY', @CurrentYear, 0),
(N'MISS', @CurrentYear, 0);
GO


/* =========================================================
   20. STOCK SUMMARY VIEW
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

    ISNULL(s.QuantityOnHand, 0)
        * ISNULL(s.AverageUnitCost, 0) AS StockValue,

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
   21. SUPPLIER BALANCES VIEW
   ========================================================= */

CREATE OR ALTER VIEW dbo.vw_SupplierBalances
AS
SELECT
    s.SupplierId,
    s.SupplierName,

    ISNULL(p.TotalPurchases, 0) AS TotalPurchases,
    ISNULL(r.TotalReturns, 0) AS TotalReturns,
    ISNULL(a.TotalPayments, 0) AS TotalPayments,

    ISNULL(p.TotalPurchases, 0)
    - ISNULL(r.TotalReturns, 0)
    - ISNULL(a.TotalPayments, 0) AS OutstandingBalance

FROM dbo.Suppliers s

OUTER APPLY
(
    SELECT SUM(TotalAmount) AS TotalPurchases
    FROM dbo.PurchaseInvoices
    WHERE SupplierId = s.SupplierId
) p

OUTER APPLY
(
    SELECT SUM(TotalAmount) AS TotalReturns
    FROM dbo.PurchaseReturns
    WHERE SupplierId = s.SupplierId
) r

OUTER APPLY
(
    SELECT SUM(AllocatedAmount) AS TotalPayments
    FROM dbo.SupplierPaymentAllocations
    WHERE SupplierId = s.SupplierId
) a

WHERE s.IsDeleted = 0;
GO


/* =========================================================
   22. VERIFICATION
   ========================================================= */

SELECT
    t.name AS TableName,
    SUM(p.rows) AS RowCount
FROM sys.tables t
INNER JOIN sys.partitions p
    ON p.object_id = t.object_id
WHERE p.index_id IN (0,1)
GROUP BY t.name
ORDER BY t.name;
GO
