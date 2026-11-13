
/* =========================================================
   RealEstateManagementDb
   Script 07 - System Tables
   SQL Server

   Requires:
   01_Core.sql
   ========================================================= */

USE [RealEstateManagementDb];
GO

/* =========================================================
   1. Attachments
   EntityType:
   1  = Sales Contract
   2  = Rental Contract
   3  = Apartment Handover
   4  = Purchase Invoice
   5  = Purchase Return
   6  = Material Issue
   7  = Person
   8  = Building
   9  = Apartment
   10 = Supplier

   EntityId is a polymorphic reference.
   ========================================================= */

CREATE TABLE dbo.Attachments
(
    AttachmentId BIGINT IDENTITY(1,1) NOT NULL,

    EntityType TINYINT NOT NULL,
    EntityId BIGINT NOT NULL,

    FileName NVARCHAR(255) NOT NULL,
    StoredFileName NVARCHAR(255) NOT NULL,

    FilePath NVARCHAR(500) NOT NULL,

    FileExtension NVARCHAR(20) NOT NULL,

    FileSizeBytes BIGINT NOT NULL,

    Description NVARCHAR(500) NULL,

    UploadedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Attachments_UploadedAt
        DEFAULT (SYSDATETIME()),

    UploadedBy BIGINT NOT NULL,

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Attachments_IsDeleted DEFAULT (0),

    CONSTRAINT PK_Attachments
        PRIMARY KEY CLUSTERED (AttachmentId),

    CONSTRAINT FK_Attachments_UploadedBy
        FOREIGN KEY (UploadedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_Attachments_EntityType
        CHECK (EntityType BETWEEN 1 AND 10),

    CONSTRAINT CK_Attachments_EntityId
        CHECK (EntityId > 0),

    CONSTRAINT CK_Attachments_FileName
        CHECK (LEN(LTRIM(RTRIM(FileName))) > 0),

    CONSTRAINT CK_Attachments_StoredFileName
        CHECK (LEN(LTRIM(RTRIM(StoredFileName))) > 0),

    CONSTRAINT CK_Attachments_FilePath
        CHECK (LEN(LTRIM(RTRIM(FilePath))) > 0),

    CONSTRAINT CK_Attachments_FileSize
        CHECK (FileSizeBytes > 0)
);
GO

CREATE INDEX IX_Attachments_Entity
ON dbo.Attachments (EntityType, EntityId)
WHERE IsDeleted = 0;
GO

CREATE INDEX IX_Attachments_UploadedBy
ON dbo.Attachments (UploadedBy, UploadedAt);
GO


/* =========================================================
   2. ActivityLogs
   ActionType:
   1 = Create
   2 = Update
   3 = Delete
   4 = Cancel
   5 = Reverse
   6 = Collect
   7 = Refund
   8 = Login
   9 = Logout
   10 = Backup
   11 = Restore
   12 = Other
   ========================================================= */

CREATE TABLE dbo.ActivityLogs
(
    ActivityLogId BIGINT IDENTITY(1,1) NOT NULL,

    UserId BIGINT NOT NULL,

    ActionType TINYINT NOT NULL,

    EntityType NVARCHAR(100) NOT NULL,
    EntityId BIGINT NULL,

    Description NVARCHAR(500) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_ActivityLogs_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_ActivityLogs
        PRIMARY KEY CLUSTERED (ActivityLogId),

    CONSTRAINT FK_ActivityLogs_Users
        FOREIGN KEY (UserId)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_ActivityLogs_ActionType
        CHECK (ActionType BETWEEN 1 AND 12),

    CONSTRAINT CK_ActivityLogs_EntityType
        CHECK (LEN(LTRIM(RTRIM(EntityType))) > 0),

    CONSTRAINT CK_ActivityLogs_Description
        CHECK (LEN(LTRIM(RTRIM(Description))) > 0)
);
GO

CREATE INDEX IX_ActivityLogs_User_Date
ON dbo.ActivityLogs (UserId, CreatedAt DESC);
GO

CREATE INDEX IX_ActivityLogs_Entity
ON dbo.ActivityLogs (EntityType, EntityId, CreatedAt DESC);
GO


/* =========================================================
   3. DocumentSequences

   Annual numbering:
   DocumentType + SequenceYear

   DocumentType examples:
   SALE, RENT, RCS, RCP, RRE, RSD,
   EXP, OINC, PUR, PRET, SPAY, MISS,
   REFUND
   ========================================================= */

CREATE TABLE dbo.DocumentSequences
(
    DocumentSequenceId INT IDENTITY(1,1) NOT NULL,

    DocumentType NVARCHAR(30) NOT NULL,

    SequenceYear SMALLINT NOT NULL,

    LastNumber INT NOT NULL
        CONSTRAINT DF_DocumentSequences_LastNumber DEFAULT (0),

    ModifiedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_DocumentSequences_ModifiedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_DocumentSequences
        PRIMARY KEY CLUSTERED (DocumentSequenceId),

    CONSTRAINT UQ_DocumentSequences_Type_Year
        UNIQUE (DocumentType, SequenceYear),

    CONSTRAINT CK_DocumentSequences_DocumentType
        CHECK (LEN(LTRIM(RTRIM(DocumentType))) > 0),

    CONSTRAINT CK_DocumentSequences_Year
        CHECK (SequenceYear BETWEEN 2000 AND 9999),

    CONSTRAINT CK_DocumentSequences_LastNumber
        CHECK (LastNumber >= 0)
);
GO


/* =========================================================
   4. BackupHistory

   BackupType:
   1 = Automatic
   2 = Manual

   Status:
   1 = Pending
   2 = Success
   3 = Failed
   4 = Partial Success
   ========================================================= */

CREATE TABLE dbo.BackupHistory
(
    BackupHistoryId BIGINT IDENTITY(1,1) NOT NULL,

    BackupType TINYINT NOT NULL,

    StartedAt DATETIME2(0) NOT NULL,

    CompletedAt DATETIME2(0) NULL,

    HostBackupPath NVARCHAR(500) NOT NULL,

    ClientBackupPath NVARCHAR(500) NULL,

    HostStatus TINYINT NOT NULL,

    ClientStatus TINYINT NOT NULL,

    BackupSizeBytes BIGINT NULL,

    ErrorMessage NVARCHAR(1000) NULL,

    CONSTRAINT PK_BackupHistory
        PRIMARY KEY CLUSTERED (BackupHistoryId),

    CONSTRAINT CK_BackupHistory_BackupType
        CHECK (BackupType IN (1, 2)),

    CONSTRAINT CK_BackupHistory_HostStatus
        CHECK (HostStatus IN (1, 2, 3, 4)),

    CONSTRAINT CK_BackupHistory_ClientStatus
        CHECK (ClientStatus IN (1, 2, 3, 4)),

    CONSTRAINT CK_BackupHistory_CompletedAt
        CHECK (
            CompletedAt IS NULL
            OR CompletedAt >= StartedAt
        ),

    CONSTRAINT CK_BackupHistory_Size
        CHECK (
            BackupSizeBytes IS NULL
            OR BackupSizeBytes >= 0
        )
);
GO

CREATE INDEX IX_BackupHistory_StartedAt
ON dbo.BackupHistory (StartedAt DESC);
GO


/* =========================================================
   End of Script 07
   ========================================================= */
