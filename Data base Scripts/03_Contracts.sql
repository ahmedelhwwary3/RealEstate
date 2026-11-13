
/* =========================================================
   RealEstateManagementDb
   Script 03 - Contracts Tables
   Requires:
   01_Core.sql
   02_RealEstate.sql
   ========================================================= */

USE [RealEstateManagementDb];
GO

/* =========================================================
   1. SalesContracts
   ========================================================= */

CREATE TABLE dbo.SalesContracts
(
    SalesContractId BIGINT IDENTITY(1,1) NOT NULL,

    ContractNumber NVARCHAR(30) NOT NULL,
    ContractDate DATE NOT NULL,

    ApartmentId BIGINT NOT NULL,
    PersonId BIGINT NOT NULL,

    -- 1 = Cash
    -- 2 = Installment
    PaymentType TINYINT NOT NULL,

    ContractPrice DECIMAL(18,2) NOT NULL,
    DownPayment DECIMAL(18,2) NOT NULL,

    InstallmentCount INT NULL,
    InstallmentInterval INT NULL,
    FirstDueDate DATE NULL,

    ExpectedHandoverDate DATE NULL,

    /* Buyer Snapshot */
    BuyerNameSnapshot NVARCHAR(150) NOT NULL,
    BuyerPhoneSnapshot NVARCHAR(30) NOT NULL,
    BuyerNationalIdSnapshot NVARCHAR(30) NULL,

    /* Apartment Snapshot */
    ApartmentNumberSnapshot NVARCHAR(30) NOT NULL,
    BuildingNameSnapshot NVARCHAR(150) NOT NULL,
    FloorNameSnapshot NVARCHAR(100) NOT NULL,
    AreaSnapshot DECIMAL(10,2) NOT NULL,
    RoomsCountSnapshot INT NOT NULL,
    BathroomsCountSnapshot INT NOT NULL,
    FinishingTypeSnapshot NVARCHAR(100) NOT NULL,

    /* Company Snapshot */
    CompanyNameSnapshot NVARCHAR(200) NOT NULL,
    CompanyAddressSnapshot NVARCHAR(500) NULL,
    CompanyPhoneSnapshot NVARCHAR(30) NULL,

    -- 1 = Active
    -- 2 = Cancelled
    -- 3 = Completed
    ContractStatus TINYINT NOT NULL
        CONSTRAINT DF_SalesContracts_Status DEFAULT (1),

    CancellationReason NVARCHAR(500) NULL,
    CancelledAt DATETIME2(0) NULL,
    CancelledBy BIGINT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_SalesContracts_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_SalesContracts
        PRIMARY KEY CLUSTERED (SalesContractId),

    CONSTRAINT UQ_SalesContracts_ContractNumber
        UNIQUE (ContractNumber),

    CONSTRAINT FK_SalesContracts_Apartments
        FOREIGN KEY (ApartmentId)
        REFERENCES dbo.Apartments (ApartmentId),

    CONSTRAINT FK_SalesContracts_People
        FOREIGN KEY (PersonId)
        REFERENCES dbo.People (PersonId),

    CONSTRAINT FK_SalesContracts_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT FK_SalesContracts_CancelledBy
        FOREIGN KEY (CancelledBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_SalesContracts_PaymentType
        CHECK (PaymentType IN (1, 2)),

    CONSTRAINT CK_SalesContracts_Status
        CHECK (ContractStatus IN (1, 2, 3)),

    CONSTRAINT CK_SalesContracts_Prices
        CHECK (
            ContractPrice > 0
            AND DownPayment >= 0
            AND DownPayment <= ContractPrice
        ),

    CONSTRAINT CK_SalesContracts_PaymentRules
        CHECK (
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
        CHECK (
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
        ),

    CONSTRAINT CK_SalesContracts_ApartmentSnapshot
        CHECK (
            AreaSnapshot > 0
            AND RoomsCountSnapshot >= 0
            AND BathroomsCountSnapshot >= 0
        )
);
GO

CREATE INDEX IX_SalesContracts_Apartment_Status
ON dbo.SalesContracts (ApartmentId, ContractStatus);
GO

CREATE INDEX IX_SalesContracts_Person
ON dbo.SalesContracts (PersonId);
GO

CREATE INDEX IX_SalesContracts_ContractDate
ON dbo.SalesContracts (ContractDate);
GO


/* =========================================================
   2. SaleInstallments
   ========================================================= */

CREATE TABLE dbo.SaleInstallments
(
    SaleInstallmentId BIGINT IDENTITY(1,1) NOT NULL,

    SalesContractId BIGINT NOT NULL,

    InstallmentNumber INT NOT NULL,
    DueDate DATE NOT NULL,

    OriginalAmount DECIMAL(18,2) NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_SaleInstallments_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_SaleInstallments
        PRIMARY KEY CLUSTERED (SaleInstallmentId),

    CONSTRAINT FK_SaleInstallments_SalesContracts
        FOREIGN KEY (SalesContractId)
        REFERENCES dbo.SalesContracts (SalesContractId),

    CONSTRAINT UQ_SaleInstallments_Number
        UNIQUE (SalesContractId, InstallmentNumber),

    CONSTRAINT CK_SaleInstallments_Number
        CHECK (InstallmentNumber > 0),

    CONSTRAINT CK_SaleInstallments_Amount
        CHECK (OriginalAmount > 0)
);
GO

CREATE INDEX IX_SaleInstallments_DueDate
ON dbo.SaleInstallments (DueDate);
GO


/* =========================================================
   3. SaleAdditionalPayments
   ReceiptId FK will be added in Script 04
   ========================================================= */

CREATE TABLE dbo.SaleAdditionalPayments
(
    SaleAdditionalPaymentId BIGINT IDENTITY(1,1) NOT NULL,

    SalesContractId BIGINT NOT NULL,

    PaymentDate DATE NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,

    ReceiptId BIGINT NULL,

    Notes NVARCHAR(500) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_SaleAdditionalPayments_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_SaleAdditionalPayments
        PRIMARY KEY CLUSTERED (SaleAdditionalPaymentId),

    CONSTRAINT FK_SaleAdditionalPayments_SalesContracts
        FOREIGN KEY (SalesContractId)
        REFERENCES dbo.SalesContracts (SalesContractId),

    CONSTRAINT FK_SaleAdditionalPayments_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_SaleAdditionalPayments_Amount
        CHECK (Amount > 0)
);
GO

CREATE INDEX IX_SaleAdditionalPayments_Contract
ON dbo.SaleAdditionalPayments (SalesContractId);
GO


/* =========================================================
   4. SaleAdditionalPaymentAllocations
   ========================================================= */

CREATE TABLE dbo.SaleAdditionalPaymentAllocations
(
    AllocationId BIGINT IDENTITY(1,1) NOT NULL,

    SaleAdditionalPaymentId BIGINT NOT NULL,
    SaleInstallmentId BIGINT NOT NULL,

    AllocatedAmount DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_SaleAdditionalPaymentAllocations
        PRIMARY KEY CLUSTERED (AllocationId),

    CONSTRAINT FK_SaleAdditionalPaymentAllocations_Payments
        FOREIGN KEY (SaleAdditionalPaymentId)
        REFERENCES dbo.SaleAdditionalPayments
            (SaleAdditionalPaymentId),

    CONSTRAINT FK_SaleAdditionalPaymentAllocations_Installments
        FOREIGN KEY (SaleInstallmentId)
        REFERENCES dbo.SaleInstallments
            (SaleInstallmentId),

    CONSTRAINT UQ_SaleAdditionalPaymentAllocations
        UNIQUE (SaleAdditionalPaymentId, SaleInstallmentId),

    CONSTRAINT CK_SaleAdditionalPaymentAllocations_Amount
        CHECK (AllocatedAmount > 0)
);
GO

CREATE INDEX IX_SaleAdditionalPaymentAllocations_Installment
ON dbo.SaleAdditionalPaymentAllocations (SaleInstallmentId);
GO


/* =========================================================
   5. RentalContracts
   ========================================================= */

CREATE TABLE dbo.RentalContracts
(
    RentalContractId BIGINT IDENTITY(1,1) NOT NULL,

    ContractNumber NVARCHAR(30) NOT NULL,
    ContractDate DATE NOT NULL,

    ApartmentId BIGINT NOT NULL,
    PersonId BIGINT NOT NULL,

    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,

    -- 1 = Days
    -- 2 = Calendar Months
    DurationUnit TINYINT NOT NULL,

    DurationValue INT NOT NULL,

    RentAmount DECIMAL(18,2) NOT NULL,

    PaymentInterval INT NOT NULL,
    FirstDueDate DATE NOT NULL,

    SecurityDepositAgreed DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_RentalContracts_SecurityDeposit
        DEFAULT (0),

    ExpectedHandoverDate DATE NULL,

    /* Tenant Snapshot */
    TenantNameSnapshot NVARCHAR(150) NOT NULL,
    TenantPhoneSnapshot NVARCHAR(30) NOT NULL,
    TenantNationalIdSnapshot NVARCHAR(30) NULL,

    /* Apartment Snapshot */
    ApartmentNumberSnapshot NVARCHAR(30) NOT NULL,
    BuildingNameSnapshot NVARCHAR(150) NOT NULL,
    FloorNameSnapshot NVARCHAR(100) NOT NULL,
    AreaSnapshot DECIMAL(10,2) NOT NULL,
    RoomsCountSnapshot INT NOT NULL,
    BathroomsCountSnapshot INT NOT NULL,
    FinishingTypeSnapshot NVARCHAR(100) NOT NULL,

    /* Company Snapshot */
    CompanyNameSnapshot NVARCHAR(200) NOT NULL,
    CompanyAddressSnapshot NVARCHAR(500) NULL,
    CompanyPhoneSnapshot NVARCHAR(30) NULL,

    -- 1 = Active
    -- 2 = Expired
    -- 3 = EarlyTerminated
    -- 4 = Cancelled
    -- 5 = Completed
    ContractStatus TINYINT NOT NULL
        CONSTRAINT DF_RentalContracts_Status DEFAULT (1),

    CancellationReason NVARCHAR(500) NULL,
    CancelledAt DATETIME2(0) NULL,
    CancelledBy BIGINT NULL,

    ActualTerminationDate DATE NULL,
    TerminationReason NVARCHAR(500) NULL,
    TerminatedBy BIGINT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_RentalContracts_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_RentalContracts
        PRIMARY KEY CLUSTERED (RentalContractId),

    CONSTRAINT UQ_RentalContracts_ContractNumber
        UNIQUE (ContractNumber),

    CONSTRAINT FK_RentalContracts_Apartments
        FOREIGN KEY (ApartmentId)
        REFERENCES dbo.Apartments (ApartmentId),

    CONSTRAINT FK_RentalContracts_People
        FOREIGN KEY (PersonId)
        REFERENCES dbo.People (PersonId),

    CONSTRAINT FK_RentalContracts_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT FK_RentalContracts_CancelledBy
        FOREIGN KEY (CancelledBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT FK_RentalContracts_TerminatedBy
        FOREIGN KEY (TerminatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_RentalContracts_Status
        CHECK (ContractStatus IN (1, 2, 3, 4, 5)),

    CONSTRAINT CK_RentalContracts_DurationUnit
        CHECK (DurationUnit IN (1, 2)),

    CONSTRAINT CK_RentalContracts_Duration
        CHECK (DurationValue > 0 AND PaymentInterval > 0),

    CONSTRAINT CK_RentalContracts_Dates
        CHECK (
            EndDate >= StartDate
            AND FirstDueDate >= StartDate
            AND FirstDueDate <= EndDate
        ),

    CONSTRAINT CK_RentalContracts_Amounts
        CHECK (
            RentAmount > 0
            AND SecurityDepositAgreed >= 0
        ),

    CONSTRAINT CK_RentalContracts_ApartmentSnapshot
        CHECK (
            AreaSnapshot > 0
            AND RoomsCountSnapshot >= 0
            AND BathroomsCountSnapshot >= 0
        ),

    CONSTRAINT CK_RentalContracts_Cancellation
        CHECK (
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
        CHECK (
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
ON dbo.RentalContracts (ApartmentId, ContractStatus);
GO

CREATE INDEX IX_RentalContracts_Person
ON dbo.RentalContracts (PersonId);
GO

CREATE INDEX IX_RentalContracts_Start_End
ON dbo.RentalContracts (StartDate, EndDate);
GO


/* =========================================================
   6. RentalInstallments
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

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_RentalInstallments_CreatedAt
        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_RentalInstallments
        PRIMARY KEY CLUSTERED (RentalInstallmentId),

    CONSTRAINT FK_RentalInstallments_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts (RentalContractId),

    CONSTRAINT UQ_RentalInstallments_Number
        UNIQUE (RentalContractId, InstallmentNumber),

    CONSTRAINT CK_RentalInstallments_Number
        CHECK (InstallmentNumber > 0),

    CONSTRAINT CK_RentalInstallments_Dates
        CHECK (
            PeriodEndDate >= PeriodStartDate
            AND DueDate >= PeriodStartDate
        ),

    CONSTRAINT CK_RentalInstallments_Amount
        CHECK (OriginalAmount > 0)
);
GO

CREATE INDEX IX_RentalInstallments_DueDate
ON dbo.RentalInstallments (DueDate);
GO


/* =========================================================
   7. RentalRentIncreases
   One rent increase per contract
   ========================================================= */

CREATE TABLE dbo.RentalRentIncreases
(
    RentalRentIncreaseId BIGINT IDENTITY(1,1) NOT NULL,

    RentalContractId BIGINT NOT NULL,

    PreviousRentAmount DECIMAL(18,2) NOT NULL,
    NewRentAmount DECIMAL(18,2) NOT NULL,

    EffectiveDate DATE NOT NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_RentalRentIncreases_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_RentalRentIncreases
        PRIMARY KEY CLUSTERED (RentalRentIncreaseId),

    CONSTRAINT FK_RentalRentIncreases_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts (RentalContractId),

    CONSTRAINT FK_RentalRentIncreases_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT UQ_RentalRentIncreases_Contract
        UNIQUE (RentalContractId),

    CONSTRAINT CK_RentalRentIncreases_Amounts
        CHECK (
            PreviousRentAmount > 0
            AND NewRentAmount > PreviousRentAmount
        )
);
GO


/* =========================================================
   8. ApartmentHandovers
   1 = Delivery to Tenant
   2 = Return from Tenant
   ========================================================= */

CREATE TABLE dbo.ApartmentHandovers
(
    ApartmentHandoverId BIGINT IDENTITY(1,1) NOT NULL,

    RentalContractId BIGINT NOT NULL,
    ApartmentId BIGINT NOT NULL,

    HandoverType TINYINT NOT NULL,
    HandoverDate DATE NOT NULL,

    -- 1 = Good
    -- 2 = Needs Maintenance
    -- 3 = Damaged
    ConditionStatus TINYINT NOT NULL,

    DamageDescription NVARCHAR(1000) NULL,
    EstimatedDamageCost DECIMAL(18,2) NULL,

    Notes NVARCHAR(1000) NULL,

    CreatedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_ApartmentHandovers_CreatedAt
        DEFAULT (SYSDATETIME()),

    CreatedBy BIGINT NOT NULL,

    CONSTRAINT PK_ApartmentHandovers
        PRIMARY KEY CLUSTERED (ApartmentHandoverId),

    CONSTRAINT FK_ApartmentHandovers_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts (RentalContractId),

    CONSTRAINT FK_ApartmentHandovers_Apartments
        FOREIGN KEY (ApartmentId)
        REFERENCES dbo.Apartments (ApartmentId),

    CONSTRAINT FK_ApartmentHandovers_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT UQ_ApartmentHandovers_Contract_Type
        UNIQUE (RentalContractId, HandoverType),

    CONSTRAINT CK_ApartmentHandovers_Type
        CHECK (HandoverType IN (1, 2)),

    CONSTRAINT CK_ApartmentHandovers_Condition
        CHECK (ConditionStatus IN (1, 2, 3)),

    CONSTRAINT CK_ApartmentHandovers_DamageCost
        CHECK (
            EstimatedDamageCost IS NULL
            OR EstimatedDamageCost >= 0
        )
);
GO

CREATE INDEX IX_ApartmentHandovers_Apartment
ON dbo.ApartmentHandovers (ApartmentId, HandoverDate);
GO


/* =========================================================
   9. RentalDepositSettlements
   One final settlement per rental contract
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

    Notes NVARCHAR(500) NULL,

    CONSTRAINT PK_RentalDepositSettlements
        PRIMARY KEY CLUSTERED (RentalDepositSettlementId),

    CONSTRAINT FK_RentalDepositSettlements_RentalContracts
        FOREIGN KEY (RentalContractId)
        REFERENCES dbo.RentalContracts (RentalContractId),

    CONSTRAINT UQ_RentalDepositSettlements_Contract
        UNIQUE (RentalContractId),

    CONSTRAINT CK_RentalDepositSettlements_Amounts
        CHECK (
            RetainedAmount >= 0
            AND RefundAmount >= 0
        ),

    CONSTRAINT CK_RentalDepositSettlements_EstimatedCost
        CHECK (
            EstimatedDamageCost IS NULL
            OR EstimatedDamageCost >= 0
        )
);
GO


/* =========================================================
   10. ContractHandoverDateHistory
   1 = Sales Contract
   2 = Rental Contract

   Polymorphic reference:
   ContractType + ContractId
   ========================================================= */

CREATE TABLE dbo.ContractHandoverDateHistory
(
    HandoverDateHistoryId BIGINT IDENTITY(1,1) NOT NULL,

    ContractType TINYINT NOT NULL,
    ContractId BIGINT NOT NULL,

    OldExpectedDate DATE NULL,
    NewExpectedDate DATE NOT NULL,

    ChangeReason NVARCHAR(500) NULL,

    ChangedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_ContractHandoverDateHistory_ChangedAt
        DEFAULT (SYSDATETIME()),

    ChangedBy BIGINT NOT NULL,

    CONSTRAINT PK_ContractHandoverDateHistory
        PRIMARY KEY CLUSTERED (HandoverDateHistoryId),

    CONSTRAINT FK_ContractHandoverDateHistory_ChangedBy
        FOREIGN KEY (ChangedBy)
        REFERENCES dbo.Users (UserId),

    CONSTRAINT CK_ContractHandoverDateHistory_Type
        CHECK (ContractType IN (1, 2))
);
GO

CREATE INDEX IX_ContractHandoverDateHistory_Contract
ON dbo.ContractHandoverDateHistory
(
    ContractType,
    ContractId,
    ChangedAt
);
GO


/* =========================================================
   End of Script 03
   ========================================================= */
