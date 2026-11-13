
/* =========================================================
   RealEstateManagementDb
   Script 02 - Real Estate Tables
   SQL Server
   Requires: 01_Core.sql
   ========================================================= */

USE [RealEstateManagementDb];
GO

/* =========================================================
   1. Buildings
   ========================================================= */

CREATE TABLE dbo.Buildings
(
    BuildingId BIGINT IDENTITY(1,1) NOT NULL,

    BuildingName NVARCHAR(150) NOT NULL,
    Address NVARCHAR(500) NULL,

    -- 1 = Under Construction
    -- 2 = Completed
    -- 3 = Stopped
    ConstructionStatus TINYINT NOT NULL,

    Notes NVARCHAR(1000) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_Buildings_IsActive DEFAULT (1),

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Buildings_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Buildings_CreatedAt DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Buildings
        PRIMARY KEY CLUSTERED (BuildingId),

    CONSTRAINT CK_Buildings_Name
        CHECK (LEN(LTRIM(RTRIM(BuildingName))) > 0),

    CONSTRAINT CK_Buildings_ConstructionStatus
        CHECK (ConstructionStatus IN (1, 2, 3))
);
GO

CREATE INDEX IX_Buildings_ConstructionStatus
ON dbo.Buildings (ConstructionStatus)
WHERE IsDeleted = 0;
GO


/* =========================================================
   2. Floors
   ========================================================= */

CREATE TABLE dbo.Floors
(
    FloorId BIGINT IDENTITY(1,1) NOT NULL,

    BuildingId BIGINT NOT NULL,

    FloorNumber INT NOT NULL,
    FloorName NVARCHAR(100) NOT NULL,

    Notes NVARCHAR(500) NULL,

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Floors_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Floors_CreatedAt DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Floors
        PRIMARY KEY CLUSTERED (FloorId),

    CONSTRAINT FK_Floors_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings (BuildingId),

    CONSTRAINT UQ_Floors_Building_FloorId
        UNIQUE (BuildingId, FloorId),

    CONSTRAINT CK_Floors_FloorNumber
        CHECK (FloorNumber >= 1),

    CONSTRAINT CK_Floors_FloorName
        CHECK (LEN(LTRIM(RTRIM(FloorName))) > 0)
);
GO

CREATE UNIQUE INDEX UX_Floors_Building_FloorNumber
ON dbo.Floors (BuildingId, FloorNumber)
WHERE IsDeleted = 0;
GO

CREATE UNIQUE INDEX UX_Floors_Building_FloorName
ON dbo.Floors (BuildingId, FloorName)
WHERE IsDeleted = 0;
GO


/* =========================================================
   3. FinishingTypes
   ========================================================= */

CREATE TABLE dbo.FinishingTypes
(
    FinishingTypeId INT IDENTITY(1,1) NOT NULL,

    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_FinishingTypes_IsActive DEFAULT (1),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_FinishingTypes_CreatedAt DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_FinishingTypes
        PRIMARY KEY CLUSTERED (FinishingTypeId),

    CONSTRAINT CK_FinishingTypes_Name
        CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);
GO

CREATE UNIQUE INDEX UX_FinishingTypes_Name
ON dbo.FinishingTypes (Name);
GO


/* =========================================================
   4. Apartments
   ========================================================= */

CREATE TABLE dbo.Apartments
(
    ApartmentId BIGINT IDENTITY(1,1) NOT NULL,

    BuildingId BIGINT NOT NULL,
    FloorId BIGINT NOT NULL,

    ApartmentNumber NVARCHAR(30) NOT NULL,

    Area DECIMAL(10,2) NULL,
    RoomsCount INT NULL,
    BathroomsCount INT NULL,

    FinishingTypeId INT NULL,

    -- 1 = Under Construction
    -- 2 = Completed
    -- 3 = Needs Maintenance
    ConstructionStatus TINYINT NOT NULL,

    SuggestedSalePrice DECIMAL(18,2) NULL,
    SuggestedRentPrice DECIMAL(18,2) NULL,

    Notes NVARCHAR(1000) NULL,

    IsBlockedForSale BIT NOT NULL
        CONSTRAINT DF_Apartments_IsBlockedForSale DEFAULT (0),

    IsBlockedForRent BIT NOT NULL
        CONSTRAINT DF_Apartments_IsBlockedForRent DEFAULT (0),

    BlockReason NVARCHAR(500) NULL,

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Apartments_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Apartments_CreatedAt DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Apartments
        PRIMARY KEY CLUSTERED (ApartmentId),

    CONSTRAINT FK_Apartments_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings (BuildingId),

    CONSTRAINT FK_Apartments_Floors
        FOREIGN KEY (BuildingId, FloorId)
        REFERENCES dbo.Floors (BuildingId, FloorId),

    CONSTRAINT FK_Apartments_FinishingTypes
        FOREIGN KEY (FinishingTypeId)
        REFERENCES dbo.FinishingTypes (FinishingTypeId),

    CONSTRAINT CK_Apartments_Number
        CHECK (LEN(LTRIM(RTRIM(ApartmentNumber))) > 0),

    CONSTRAINT CK_Apartments_Area
        CHECK (Area IS NULL OR Area > 0),

    CONSTRAINT CK_Apartments_RoomsCount
        CHECK (RoomsCount IS NULL OR RoomsCount >= 0),

    CONSTRAINT CK_Apartments_BathroomsCount
        CHECK (BathroomsCount IS NULL OR BathroomsCount >= 0),

    CONSTRAINT CK_Apartments_ConstructionStatus
        CHECK (ConstructionStatus IN (1, 2, 3)),

    CONSTRAINT CK_Apartments_SuggestedSalePrice
        CHECK (SuggestedSalePrice IS NULL OR SuggestedSalePrice >= 0),

    CONSTRAINT CK_Apartments_SuggestedRentPrice
        CHECK (SuggestedRentPrice IS NULL OR SuggestedRentPrice >= 0)
);
GO

CREATE UNIQUE INDEX UX_Apartments_Building_ApartmentNumber
ON dbo.Apartments (BuildingId, ApartmentNumber)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Apartments_FloorId
ON dbo.Apartments (FloorId)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Apartments_FinishingTypeId
ON dbo.Apartments (FinishingTypeId);
GO

CREATE INDEX IX_Apartments_ConstructionStatus
ON dbo.Apartments (ConstructionStatus)
WHERE IsDeleted = 0;
GO


/* =========================================================
   5. People
   ========================================================= */

CREATE TABLE dbo.People
(
    PersonId BIGINT IDENTITY(1,1) NOT NULL,

    FullName NVARCHAR(150) NOT NULL,

    Phone NVARCHAR(30) NOT NULL,
    AlternatePhone NVARCHAR(30) NULL,

    NationalId NVARCHAR(30) NULL,

    Address NVARCHAR(500) NULL,
    Notes NVARCHAR(1000) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_People_IsActive DEFAULT (1),

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_People_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_People_CreatedAt DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    ModifiedAt DATETIME2(0) NULL,
    ModifiedBy BIGINT NULL,

    CONSTRAINT PK_People
        PRIMARY KEY CLUSTERED (PersonId),

    CONSTRAINT FK_People_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT FK_People_ModifiedBy
        FOREIGN KEY (ModifiedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_People_FullName
        CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),

    CONSTRAINT CK_People_Phone
        CHECK (LEN(LTRIM(RTRIM(Phone))) > 0)
);
GO

CREATE INDEX IX_People_FullName
ON dbo.People (FullName)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_People_Phone
ON dbo.People (Phone)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_People_NationalId
ON dbo.People (NationalId)
WHERE NationalId IS NOT NULL
  AND IsDeleted = 0;
GO


/* =========================================================
   End of Script 02
   ========================================================= */
