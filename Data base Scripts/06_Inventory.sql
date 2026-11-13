
/* =========================================================
   RealEstateManagementDb
   Script 06 - Inventory Tables
   SQL Server

   Requires:
   01_Core.sql
   02_RealEstate.sql
   03_Contracts.sql
   04_Financial.sql
   05_Suppliers.sql
   ========================================================= */

USE [RealEstateManagementDb];
GO

/* =========================================================
   1. ItemCategories
   Admin-only management
   ========================================================= */

CREATE TABLE dbo.ItemCategories
(
    ItemCategoryId INT IDENTITY(1,1) NOT NULL,

    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_ItemCategories_IsActive DEFAULT (1),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_ItemCategories_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_ItemCategories
        PRIMARY KEY CLUSTERED (ItemCategoryId),

    CONSTRAINT CK_ItemCategories_Name
        CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);
GO

CREATE UNIQUE INDEX UX_ItemCategories_Name
ON dbo.ItemCategories (Name);
GO


/* =========================================================
   2. UnitsOfMeasure
   One base unit per item
   ========================================================= */

CREATE TABLE dbo.UnitsOfMeasure
(
    UnitId INT IDENTITY(1,1) NOT NULL,

    UnitName NVARCHAR(50) NOT NULL,
    UnitSymbol NVARCHAR(20) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_UnitsOfMeasure_IsActive DEFAULT (1),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_UnitsOfMeasure_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_UnitsOfMeasure
        PRIMARY KEY CLUSTERED (UnitId),

    CONSTRAINT CK_UnitsOfMeasure_Name
        CHECK (LEN(LTRIM(RTRIM(UnitName))) > 0)
);
GO

CREATE UNIQUE INDEX UX_UnitsOfMeasure_UnitName
ON dbo.UnitsOfMeasure (UnitName);
GO


/* =========================================================
   3. Items
   ========================================================= */

CREATE TABLE dbo.Items
(
    ItemId BIGINT IDENTITY(1,1) NOT NULL,

    ItemName NVARCHAR(200) NOT NULL,

    ItemCategoryId INT NOT NULL,
    UnitId INT NOT NULL,

    Description NVARCHAR(500) NULL,

    Barcode NVARCHAR(100) NULL,

    MinimumStock DECIMAL(18,3) NOT NULL
        CONSTRAINT DF_Items_MinimumStock DEFAULT (0),

    IsActive BIT NOT NULL
        CONSTRAINT DF_Items_IsActive DEFAULT (1),

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Items_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Items_CreatedAt DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,

    CONSTRAINT PK_Items
        PRIMARY KEY CLUSTERED (ItemId),

    CONSTRAINT FK_Items_Categories
        FOREIGN KEY (ItemCategoryId)
        REFERENCES dbo.ItemCategories (ItemCategoryId),

    CONSTRAINT FK_Items_Units
        FOREIGN KEY (UnitId)
        REFERENCES dbo.UnitsOfMeasure (UnitId),

    CONSTRAINT FK_Items_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT FK_Items_ModifiedBy
        FOREIGN KEY (ModifiedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_Items_Name
        CHECK (LEN(LTRIM(RTRIM(ItemName))) > 0),

    CONSTRAINT CK_Items_MinimumStock
        CHECK (MinimumStock >= 0)
);
GO

CREATE UNIQUE INDEX UX_Items_Barcode
ON dbo.Items (Barcode)
WHERE Barcode IS NOT NULL
  AND IsDeleted = 0;
GO

CREATE INDEX IX_Items_Name
ON dbo.Items (ItemName)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Items_Category
ON dbo.Items (ItemCategoryId)
WHERE IsDeleted = 0;
GO


/* =========================================================
   4. ItemStockBalances
   One row per item.
   QuantityOnHand must never be negative.
   ========================================================= */

CREATE TABLE dbo.ItemStockBalances
(
    ItemStockBalanceId BIGINT IDENTITY(1,1) NOT NULL,

    ItemId BIGINT NOT NULL,

    QuantityOnHand DECIMAL(18,3) NOT NULL
        CONSTRAINT DF_ItemStockBalances_Quantity DEFAULT (0),

    AverageUnitCost DECIMAL(18,4) NOT NULL
        CONSTRAINT DF_ItemStockBalances_AverageCost DEFAULT (0),

    LastUpdatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_ItemStockBalances_LastUpdated
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_ItemStockBalances
        PRIMARY KEY CLUSTERED (ItemStockBalanceId),

    CONSTRAINT FK_ItemStockBalances_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items (ItemId),

    CONSTRAINT UQ_ItemStockBalances_Item
        UNIQUE (ItemId),

    CONSTRAINT CK_ItemStockBalances_Quantity
        CHECK (QuantityOnHand >= 0),

    CONSTRAINT CK_ItemStockBalances_AverageCost
        CHECK (AverageUnitCost >= 0)
);
GO


/* =========================================================
   5. InventoryMovements
   ReferenceType:
   1 = Purchase Invoice Item
   2 = Purchase Return Item
   3 = Material Issue Item
   4 = Reversal

   ReferenceId is polymorphic and validated by service.
   ========================================================= */

CREATE TABLE dbo.InventoryMovements
(
    InventoryMovementId BIGINT IDENTITY(1,1) NOT NULL,

    ItemId BIGINT NOT NULL,

    MovementType TINYINT NOT NULL,

    ReferenceType TINYINT NOT NULL,
    ReferenceId BIGINT NOT NULL,

    ReferenceNumber NVARCHAR(40) NOT NULL,

    MovementDate DATE NOT NULL,

    QuantityIn DECIMAL(18,3) NOT NULL
        CONSTRAINT DF_InventoryMovements_QuantityIn DEFAULT (0),

    QuantityOut DECIMAL(18,3) NOT NULL
        CONSTRAINT DF_InventoryMovements_QuantityOut DEFAULT (0),

    UnitCost DECIMAL(18,4) NOT NULL,

    TotalCost DECIMAL(18,2) NOT NULL,

    QuantityAfter DECIMAL(18,3) NOT NULL,

    AverageCostAfter DECIMAL(18,4) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_InventoryMovements_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_InventoryMovements
        PRIMARY KEY CLUSTERED (InventoryMovementId),

    CONSTRAINT FK_InventoryMovements_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items (ItemId),

    CONSTRAINT FK_InventoryMovements_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_InventoryMovements_MovementType
        CHECK (MovementType IN (1, 2, 3, 4)),

    CONSTRAINT CK_InventoryMovements_ReferenceType
        CHECK (ReferenceType IN (1, 2, 3, 4)),

    CONSTRAINT CK_InventoryMovements_Quantities
        CHECK (
            (QuantityIn > 0 AND QuantityOut = 0)
            OR
            (QuantityOut > 0 AND QuantityIn = 0)
        ),

    CONSTRAINT CK_InventoryMovements_Costs
        CHECK (
            UnitCost >= 0
            AND TotalCost >= 0
            AND QuantityAfter >= 0
            AND AverageCostAfter >= 0
        )
);
GO

CREATE INDEX IX_InventoryMovements_Item_Date
ON dbo.InventoryMovements (ItemId, MovementDate, InventoryMovementId);
GO

CREATE INDEX IX_InventoryMovements_Reference
ON dbo.InventoryMovements (ReferenceType, ReferenceId);
GO


/* =========================================================
   6. MaterialIssues
   One issue document belongs to one building.
   ========================================================= */

CREATE TABLE dbo.MaterialIssues
(
    MaterialIssueId BIGINT IDENTITY(1,1) NOT NULL,

    IssueNumber NVARCHAR(30) NOT NULL,

    BuildingId BIGINT NOT NULL,

    IssueDate DATE NOT NULL,

    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_MaterialIssues_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_MaterialIssues
        PRIMARY KEY CLUSTERED (MaterialIssueId),

    CONSTRAINT UQ_MaterialIssues_IssueNumber
        UNIQUE (IssueNumber),

    CONSTRAINT FK_MaterialIssues_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings (BuildingId),

    CONSTRAINT FK_MaterialIssues_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId)
);
GO

CREATE INDEX IX_MaterialIssues_Building_Date
ON dbo.MaterialIssues (BuildingId, IssueDate);
GO


/* =========================================================
   7. MaterialIssueItems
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

    CONSTRAINT FK_MaterialIssueItems_MaterialIssues
        FOREIGN KEY (MaterialIssueId)
        REFERENCES dbo.MaterialIssues (MaterialIssueId),

    CONSTRAINT FK_MaterialIssueItems_Items
        FOREIGN KEY (ItemId)
        REFERENCES dbo.Items (ItemId),

    CONSTRAINT CK_MaterialIssueItems_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_MaterialIssueItems_Costs
        CHECK (
            AverageUnitCost >= 0
            AND TotalCost >= 0
        )
);
GO

CREATE INDEX IX_MaterialIssueItems_Issue
ON dbo.MaterialIssueItems (MaterialIssueId);
GO

CREATE INDEX IX_MaterialIssueItems_Item
ON dbo.MaterialIssueItems (ItemId);
GO


/* =========================================================
   8. Seed initial units of measure
   These are examples and can be changed later.
   ========================================================= */

INSERT INTO dbo.UnitsOfMeasure
(
    UnitName,
    UnitSymbol
)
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


/* =========================================================
   End of Script 06
   ========================================================= */
