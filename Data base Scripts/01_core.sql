
/* =========================================================
   RealEstateManagementDb
   Script 01 - Core Tables
   SQL Server
   ========================================================= */

USE [RealEstateManagementDb];
GO

/* =========================================================
   1. Users
   ========================================================= */

CREATE TABLE dbo.Users
(
    UserId BIGINT IDENTITY(1,1) NOT NULL,

    Username NVARCHAR(50) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,

    -- 1 = Administrator
    -- 2 = Employee
    UserType TINYINT NOT NULL,

    IsActive BIT NOT NULL
        CONSTRAINT DF_Users_IsActive DEFAULT (1),

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Users_IsDeleted DEFAULT (0),

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Users
        PRIMARY KEY CLUSTERED (UserId),

    CONSTRAINT CK_Users_UserType
        CHECK (UserType IN (1, 2)),

    CONSTRAINT CK_Users_Username_NotEmpty
        CHECK (LEN(LTRIM(RTRIM(Username))) > 0),

    CONSTRAINT CK_Users_FullName_NotEmpty
        CHECK (LEN(LTRIM(RTRIM(FullName))) > 0)
);
GO

/* Username must be unique among non-deleted accounts.
   Disabling an account does NOT free its username.
   Soft deleting an account DOES free its username. */

CREATE UNIQUE INDEX UX_Users_Username
ON dbo.Users (Username)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Users_UserType_IsActive
ON dbo.Users (UserType, IsActive)
WHERE IsDeleted = 0;
GO


/* =========================================================
   2. CompanyInformation
   Single-row configuration table
   ========================================================= */

CREATE TABLE dbo.CompanyInformation
(
    CompanyInformationId INT NOT NULL
        CONSTRAINT DF_CompanyInformation_Id DEFAULT (1),

    CompanyName NVARCHAR(200) NOT NULL,
    Address NVARCHAR(500) NULL,
    Phone NVARCHAR(30) NULL,
    LogoPath NVARCHAR(500) NULL,

    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT PK_CompanyInformation
        PRIMARY KEY (CompanyInformationId),

    CONSTRAINT CK_CompanyInformation_SingleRow
        CHECK (CompanyInformationId = 1),

    CONSTRAINT CK_CompanyInformation_Name_NotEmpty
        CHECK (LEN(LTRIM(RTRIM(CompanyName))) > 0)
);
GO


/* =========================================================
   3. SystemSettings
   Single-row configuration table
   ========================================================= */

CREATE TABLE dbo.SystemSettings
(
    SystemSettingsId INT NOT NULL
        CONSTRAINT DF_SystemSettings_Id DEFAULT (1),

    AdminAutoLockMinutes SMALLINT NULL,
    EmployeeAutoLockMinutes SMALLINT NULL,

    BackupEnabled BIT NOT NULL
        CONSTRAINT DF_SystemSettings_BackupEnabled DEFAULT (1),

    BackupTime TIME(0) NULL,

    HostBackupPath NVARCHAR(500) NOT NULL,
    ClientBackupPath NVARCHAR(500) NULL,

    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT PK_SystemSettings
        PRIMARY KEY (SystemSettingsId),

    CONSTRAINT CK_SystemSettings_SingleRow
        CHECK (SystemSettingsId = 1),

    CONSTRAINT CK_SystemSettings_AdminAutoLock
        CHECK (
            AdminAutoLockMinutes IS NULL
            OR AdminAutoLockMinutes > 0
        ),

    CONSTRAINT CK_SystemSettings_EmployeeAutoLock
        CHECK (
            EmployeeAutoLockMinutes IS NULL
            OR EmployeeAutoLockMinutes > 0
        ),

    CONSTRAINT CK_SystemSettings_HostBackupPath
        CHECK (LEN(LTRIM(RTRIM(HostBackupPath))) > 0)
);
GO


/* =========================================================
   4. Initial Configuration Records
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
    NULL,
    1,
    '23:00:00',
    N'C:\RealEstateManagement\Backups',
    NULL
);
GO
