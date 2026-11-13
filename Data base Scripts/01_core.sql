
/* =========================================================
   Real Estate Management System
   Database V3 - Script 01
   Core & Real Estate
   SQL Server Express
   ========================================================= */

USE master;
GO

IF DB_ID(N'RealEstateManagementDb') IS NULL
BEGIN
    CREATE DATABASE RealEstateManagementDb;
END;
GO

USE RealEstateManagementDb;
GO

SET NOCOUNT ON;
GO

/* =========================================================
   1. USERS
   ========================================================= */

CREATE TABLE dbo.Users
(
    UserId BIGINT IDENTITY(1,1) NOT NULL,
    Username NVARCHAR(50) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,

    UserType TINYINT NOT NULL,
    -- 1 Administrator
    -- 2 Employee

    IsActive BIT NOT NULL
        CONSTRAINT DF_Users_IsActive DEFAULT (1),

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Users_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Users
        PRIMARY KEY CLUSTERED (UserId),

    CONSTRAINT CK_Users_UserType
        CHECK (UserType IN (1,2)),

    CONSTRAINT CK_Users_Username
        CHECK (LEN(LTRIM(RTRIM(Username))) > 0),

    CONSTRAINT CK_Users_FullName
        CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),

    CONSTRAINT CK_Users_PasswordHash
        CHECK (LEN(PasswordHash) > 0)
);
GO

CREATE UNIQUE INDEX UX_Users_Username
ON dbo.Users(Username)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Users_UserType_IsActive
ON dbo.Users(UserType, IsActive)
WHERE IsDeleted = 0;
GO


/* =========================================================
   2. COMPANY INFORMATION
   ========================================================= */

CREATE TABLE dbo.CompanyInformation
(
    CompanyInformationId INT NOT NULL
        CONSTRAINT DF_CompanyInformation_Id DEFAULT (1),

    CompanyName NVARCHAR(200) NOT NULL,
    Address NVARCHAR(500) NULL,
    Phone NVARCHAR(30) NULL,
    LogoPath NVARCHAR(500) NULL,

    ModifiedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_CompanyInformation_ModifiedAt
        DEFAULT (SYSDATETIME()),

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_CompanyInformation
        PRIMARY KEY CLUSTERED (CompanyInformationId),

    CONSTRAINT CK_CompanyInformation_SingleRow
        CHECK (CompanyInformationId = 1),

    CONSTRAINT CK_CompanyInformation_Name
        CHECK (LEN(LTRIM(RTRIM(CompanyName))) > 0)
);
GO


/* =========================================================
   3. SYSTEM SETTINGS
   ========================================================= */

CREATE TABLE dbo.SystemSettings
(
    SystemSettingsId INT NOT NULL
        CONSTRAINT DF_SystemSettings_Id DEFAULT (1),

    AdminAutoLockMinutes SMALLINT NULL,
    EmployeeAutoLockMinutes SMALLINT NULL,

    BackupEnabled BIT NOT NULL
        CONSTRAINT DF_SystemSettings_BackupEnabled DEFAULT (1),

    BackupTime TIME(0) NOT NULL
        CONSTRAINT DF_SystemSettings_BackupTime
        DEFAULT ('23:00'),

    HostBackupPath NVARCHAR(500) NULL,
    ClientBackupPath NVARCHAR(500) NULL,

    ModifiedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_SystemSettings_ModifiedAt
        DEFAULT (SYSDATETIME()),

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_SystemSettings
        PRIMARY KEY CLUSTERED (SystemSettingsId),

    CONSTRAINT CK_SystemSettings_SingleRow
        CHECK (SystemSettingsId = 1),

    CONSTRAINT CK_SystemSettings_AdminLock
        CHECK (
            AdminAutoLockMinutes IS NULL
            OR AdminAutoLockMinutes > 0
        ),

    CONSTRAINT CK_SystemSettings_EmployeeLock
        CHECK (
            EmployeeAutoLockMinutes IS NULL
            OR EmployeeAutoLockMinutes > 0
        )
);
GO


/* =========================================================
   4. BUILDINGS
   ========================================================= */

CREATE TABLE dbo.Buildings
(
    BuildingId BIGINT IDENTITY(1,1) NOT NULL,

    BuildingName NVARCHAR(150) NOT NULL,
    Address NVARCHAR(500) NULL,

    ConstructionStatus TINYINT NOT NULL,
    -- 1 Under Construction
    -- 2 Completed
    -- 3 Stopped

    Notes NVARCHAR(1000) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_Buildings_IsActive DEFAULT (1),

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Buildings_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Buildings_CreatedAt DEFAULT (SYSDATETIME()),

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Buildings
        PRIMARY KEY CLUSTERED (BuildingId),

    CONSTRAINT CK_Buildings_Status
        CHECK (ConstructionStatus IN (1,2,3)),

    CONSTRAINT CK_Buildings_Name
        CHECK (LEN(LTRIM(RTRIM(BuildingName))) > 0)
);
GO

CREATE INDEX IX_Buildings_Name
ON dbo.Buildings(BuildingName)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Buildings_Status
ON dbo.Buildings(ConstructionStatus, IsActive)
WHERE IsDeleted = 0;
GO


/* =========================================================
   5. FLOORS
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

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Floors
        PRIMARY KEY CLUSTERED (FloorId),

    CONSTRAINT FK_Floors_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings(BuildingId),

    CONSTRAINT UQ_Floors_Building_FloorId
        UNIQUE (BuildingId, FloorId),

    CONSTRAINT CK_Floors_Name
        CHECK (LEN(LTRIM(RTRIM(FloorName))) > 0)
);
GO

CREATE UNIQUE INDEX UX_Floors_Building_Number
ON dbo.Floors(BuildingId, FloorNumber)
WHERE IsDeleted = 0;
GO

CREATE UNIQUE INDEX UX_Floors_Building_Name
ON dbo.Floors(BuildingId, FloorName)
WHERE IsDeleted = 0;
GO


/* =========================================================
   6. FINISHING TYPES
   ========================================================= */

CREATE TABLE dbo.FinishingTypes
(
    FinishingTypeId INT IDENTITY(1,1) NOT NULL,

    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_FinishingTypes_IsActive DEFAULT (1),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_FinishingTypes_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_FinishingTypes
        PRIMARY KEY CLUSTERED (FinishingTypeId),

    CONSTRAINT CK_FinishingTypes_Name
        CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);
GO

CREATE UNIQUE INDEX UX_FinishingTypes_Name
ON dbo.FinishingTypes(Name);
GO


/* =========================================================
   7. APARTMENTS
   ========================================================= */

CREATE TABLE dbo.Apartments
(
    ApartmentId BIGINT IDENTITY(1,1) NOT NULL,

    BuildingId BIGINT NOT NULL,
    FloorId BIGINT NOT NULL,

    ApartmentNumber NVARCHAR(30) NOT NULL,

    Area DECIMAL(10,2) NOT NULL,
    RoomsCount TINYINT NOT NULL,
    BathroomsCount TINYINT NOT NULL,

    FinishingTypeId INT NULL,

    ConstructionStatus TINYINT NOT NULL,
    -- 1 Under Construction
    -- 2 Completed
    -- 3 Needs Maintenance

    SuggestedSalePrice DECIMAL(18,2) NULL,
    SuggestedRentPrice DECIMAL(18,2) NULL,

    Notes NVARCHAR(1000) NULL,

    IsBlockedForSale BIT NOT NULL
        CONSTRAINT DF_Apartments_BlockedForSale DEFAULT (0),

    IsBlockedForRent BIT NOT NULL
        CONSTRAINT DF_Apartments_BlockedForRent DEFAULT (0),

    BlockReason NVARCHAR(500) NULL,

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Apartments_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Apartments_CreatedAt DEFAULT (SYSDATETIME()),

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_Apartments
        PRIMARY KEY CLUSTERED (ApartmentId),

    CONSTRAINT FK_Apartments_Buildings
        FOREIGN KEY (BuildingId)
        REFERENCES dbo.Buildings(BuildingId),

    CONSTRAINT FK_Apartments_Floors
        FOREIGN KEY (BuildingId, FloorId)
        REFERENCES dbo.Floors(BuildingId, FloorId),

    CONSTRAINT FK_Apartments_FinishingTypes
        FOREIGN KEY (FinishingTypeId)
        REFERENCES dbo.FinishingTypes(FinishingTypeId),

    CONSTRAINT CK_Apartments_Area
        CHECK (Area > 0),

    CONSTRAINT CK_Apartments_Rooms
        CHECK (RoomsCount >= 0 AND BathroomsCount >= 0),

    CONSTRAINT CK_Apartments_Status
        CHECK (ConstructionStatus IN (1,2,3)),

    CONSTRAINT CK_Apartments_SalePrice
        CHECK (SuggestedSalePrice IS NULL OR SuggestedSalePrice >= 0),

    CONSTRAINT CK_Apartments_RentPrice
        CHECK (SuggestedRentPrice IS NULL OR SuggestedRentPrice >= 0),

    CONSTRAINT CK_Apartments_Number
        CHECK (LEN(LTRIM(RTRIM(ApartmentNumber))) > 0)
);
GO

CREATE UNIQUE INDEX UX_Apartments_Building_Number
ON dbo.Apartments(BuildingId, ApartmentNumber)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Apartments_Building_Floor
ON dbo.Apartments(BuildingId, FloorId)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Apartments_ConstructionStatus
ON dbo.Apartments(ConstructionStatus)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Apartments_FinishingType
ON dbo.Apartments(FinishingTypeId)
WHERE IsDeleted = 0
AND FinishingTypeId IS NOT NULL;
GO


/* =========================================================
   8. PEOPLE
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

    RowVersion ROWVERSION NOT NULL,

    CONSTRAINT PK_People
        PRIMARY KEY CLUSTERED (PersonId),

    CONSTRAINT FK_People_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT FK_People_ModifiedBy
        FOREIGN KEY (ModifiedBy)
        REFERENCES dbo.Users(UserId),

    CONSTRAINT CK_People_FullName
        CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),

    CONSTRAINT CK_People_Phone
        CHECK (LEN(LTRIM(RTRIM(Phone))) > 0)
);
GO

CREATE INDEX IX_People_FullName
ON dbo.People(FullName)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_People_Phone
ON dbo.People(Phone)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_People_NationalId
ON dbo.People(NationalId)
WHERE IsDeleted = 0
AND NationalId IS NOT NULL;
GO


/* =========================================================
   9. INITIAL DATA
   ========================================================= */

INSERT INTO dbo.CompanyInformation
(
    CompanyInformationId,
    CompanyName
)
VALUES
(
    1,
    N'اسم الشركة'
);
GO

INSERT INTO dbo.SystemSettings
(
    SystemSettingsId,
    AdminAutoLockMinutes,
    EmployeeAutoLockMinutes,
    BackupEnabled,
    BackupTime,
    HostBackupPath,
    ClientBackupPath
)
VALUES
(
    1,
    NULL,
    10,
    1,
    '23:00',
    N'C:\RealEstateManagement\Backups',
    N'C:\RealEstateManagement\Backups'
);
GO


/* =========================================================
   10. VERIFY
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
