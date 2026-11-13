
/* =========================================================
   08_Constraints_Indexes.sql
   Part 1 - Receipt Allocation Corrections
   ========================================================= */

USE [RealEstateManagementDb];
GO

ALTER TABLE dbo.ReceiptAllocations
DROP CONSTRAINT CK_ReceiptAllocations_OneTarget;
GO

ALTER TABLE dbo.ReceiptAllocations
ADD
    SaleAdditionalPaymentId BIGINT NULL,
    AllocationType TINYINT NULL;
GO

ALTER TABLE dbo.ReceiptAllocations
ALTER COLUMN AllocationType TINYINT NOT NULL;
GO

ALTER TABLE dbo.ReceiptAllocations
ADD CONSTRAINT FK_ReceiptAllocations_AdditionalPayments
FOREIGN KEY (SaleAdditionalPaymentId)
REFERENCES dbo.SaleAdditionalPayments (SaleAdditionalPaymentId);
GO

ALTER TABLE dbo.ReceiptAllocations
ADD CONSTRAINT CK_ReceiptAllocations_OneTarget
CHECK
(
    (CASE WHEN SalesContractId IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN SaleInstallmentId IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN SaleAdditionalPaymentId IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN RentalContractId IS NOT NULL THEN 1 ELSE 0 END) +
    (CASE WHEN RentalInstallmentId IS NOT NULL THEN 1 ELSE 0 END)
    = 1
);
GO

ALTER TABLE dbo.ReceiptAllocations
ADD CONSTRAINT CK_ReceiptAllocations_AllocationType
CHECK
(
    (AllocationType = 1 AND SalesContractId IS NOT NULL)
    OR
    (AllocationType = 2 AND SaleInstallmentId IS NOT NULL)
    OR
    (AllocationType = 3 AND SaleAdditionalPaymentId IS NOT NULL)
    OR
    (AllocationType = 4 AND RentalInstallmentId IS NOT NULL)
    OR
    (AllocationType = 5 AND RentalContractId IS NOT NULL)
);
GO

CREATE INDEX IX_ReceiptAllocations_AdditionalPayment
ON dbo.ReceiptAllocations (SaleAdditionalPaymentId)
WHERE SaleAdditionalPaymentId IS NOT NULL;
GO

/* An additional payment must always have its receipt. */
ALTER TABLE dbo.SaleAdditionalPayments
ALTER COLUMN ReceiptId BIGINT NOT NULL;
GO
















/* =========================================================
   Part 2 - Supplier and Contract Consistency
   ========================================================= */

/* Each payment allocation must belong to the same supplier
   as the invoice being paid. */

CREATE OR ALTER TRIGGER dbo.TR_SupplierPaymentAllocations_Validate
ON dbo.SupplierPaymentAllocations
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted i
        INNER JOIN dbo.SupplierPayments p
            ON p.SupplierPaymentId = i.SupplierPaymentId
        INNER JOIN dbo.PurchaseInvoices pi
            ON pi.PurchaseInvoiceId = i.PurchaseInvoiceId
        WHERE p.SupplierId <> pi.SupplierId
    )
    BEGIN
        THROW 51001,
            'Supplier payment and purchase invoice must belong to the same supplier.',
            1;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.SupplierPaymentAllocations a
        INNER JOIN dbo.SupplierPayments p
            ON p.SupplierPaymentId = a.SupplierPaymentId
        GROUP BY a.SupplierPaymentId, p.Amount
        HAVING SUM(a.AllocatedAmount) > p.Amount
    )
    BEGIN
        THROW 51002,
            'Total payment allocations cannot exceed the payment amount.',
            1;
    END;
END;
GO


/* Each purchase return must belong to the supplier
   of its original purchase invoice. */

CREATE OR ALTER TRIGGER dbo.TR_PurchaseReturns_ValidateSupplier
ON dbo.PurchaseReturns
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted r
        INNER JOIN dbo.PurchaseInvoices pi
            ON pi.PurchaseInvoiceId = r.PurchaseInvoiceId
        WHERE r.SupplierId <> pi.SupplierId
    )
    BEGIN
        THROW 51003,
            'Purchase return supplier must match the original invoice supplier.',
            1;
    END;
END;
GO


/* Each returned item must match the original invoice line. */

CREATE OR ALTER TRIGGER dbo.TR_PurchaseReturnItems_Validate
ON dbo.PurchaseReturnItems
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted r
        INNER JOIN dbo.PurchaseInvoiceItems pi
            ON pi.PurchaseInvoiceItemId = r.PurchaseInvoiceItemId
        WHERE r.ItemId <> pi.ItemId
    )
    BEGIN
        THROW 51004,
            'Returned item must match the original purchase invoice item.',
            1;
    END;
END;
GO


/* Each material issue item should appear once per issue. */

CREATE UNIQUE INDEX UX_MaterialIssueItems_Issue_Item
ON dbo.MaterialIssueItems (MaterialIssueId, ItemId);
GO


/* Each purchase invoice should contain an item only once. */

CREATE UNIQUE INDEX UX_PurchaseInvoiceItems_Invoice_Item
ON dbo.PurchaseInvoiceItems (PurchaseInvoiceId, ItemId);
GO


/* Each purchase return should contain an original invoice line once. */

CREATE UNIQUE INDEX UX_PurchaseReturnItems_Return_InvoiceItem
ON dbo.PurchaseReturnItems (PurchaseReturnId, PurchaseInvoiceItemId);
GO












/* =========================================================
   Part 3 - Receipt Allocation Validation
   ========================================================= */

CREATE OR ALTER TRIGGER dbo.TR_ReceiptAllocations_Validate
ON dbo.ReceiptAllocations
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    /* Allocation type must match receipt type. */
    IF EXISTS
    (
        SELECT 1
        FROM inserted a
        INNER JOIN dbo.Receipts r ON r.ReceiptId = a.ReceiptId
        WHERE
            (r.ReceiptType = 1 AND a.AllocationType <> 1)
            OR (r.ReceiptType = 2 AND a.AllocationType <> 2)
            OR (r.ReceiptType = 3 AND a.AllocationType <> 3)
            OR (r.ReceiptType = 4 AND a.AllocationType <> 4)
            OR (r.ReceiptType = 5 AND a.AllocationType <> 5)
            OR (r.ReceiptType = 6)
    )
    BEGIN
        THROW 51005,
            'Receipt type does not match its allocation type.',
            1;
    END;

    /* Installment must belong to the specified contract. */
    IF EXISTS
    (
        SELECT 1
        FROM inserted a
        INNER JOIN dbo.SaleInstallments i
            ON i.SaleInstallmentId = a.SaleInstallmentId
        WHERE i.SalesContractId IS NULL
           OR (a.SalesContractId IS NOT NULL
               AND a.SalesContractId <> i.SalesContractId)
    )
    BEGIN
        THROW 51006,
            'Sale installment allocation has an invalid contract.',
            1;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM inserted a
        INNER JOIN dbo.RentalInstallments i
            ON i.RentalInstallmentId = a.RentalInstallmentId
        WHERE a.RentalContractId IS NOT NULL
          AND a.RentalContractId <> i.RentalContractId
    )
    BEGIN
        THROW 51007,
            'Rental installment allocation has an invalid contract.',
            1;
    END;

    /* Additional payment and its receipt must match. */
    IF EXISTS
    (
        SELECT 1
        FROM inserted a
        INNER JOIN dbo.SaleAdditionalPayments p
            ON p.SaleAdditionalPaymentId = a.SaleAdditionalPaymentId
        WHERE p.ReceiptId <> a.ReceiptId
    )
    BEGIN
        THROW 51008,
            'Additional payment must use its linked receipt.',
            1;
    END;

    /* Prevent allocations from exceeding receipt amount. */
    IF EXISTS
    (
        SELECT 1
        FROM dbo.ReceiptAllocations a
        INNER JOIN dbo.Receipts r
            ON r.ReceiptId = a.ReceiptId
        GROUP BY a.ReceiptId, r.Amount
        HAVING SUM(a.AllocatedAmount) > r.Amount
    )
    BEGIN
        THROW 51009,
            'Receipt allocations cannot exceed receipt amount.',
            1;
    END;
END;
GO


/* An additional payment must match the amount and type
   of its linked receipt. */

CREATE OR ALTER TRIGGER dbo.TR_SaleAdditionalPayments_ValidateReceipt
ON dbo.SaleAdditionalPayments
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted p
        INNER JOIN dbo.Receipts r
            ON r.ReceiptId = p.ReceiptId
        WHERE r.ReceiptType <> 3
           OR r.Amount <> p.Amount
    )
    BEGIN
        THROW 51010,
            'Additional payment must match a Sale Additional Payment receipt.',
            1;
    END;
END;
GO












/* =========================================================
   Part 4 - Apartment Contract Conflicts
   ========================================================= */

/* One non-cancelled sale contract per apartment. */

CREATE UNIQUE INDEX UX_SalesContracts_Apartment_NotCancelled
ON dbo.SalesContracts (ApartmentId)
WHERE ContractStatus <> 2;
GO


/* A new sale cannot be created if an earlier rental contract
   has not been returned through a return handover. */

CREATE OR ALTER TRIGGER dbo.TR_SalesContracts_CheckRentalConflict
ON dbo.SalesContracts
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted s
        INNER JOIN dbo.RentalContracts r WITH (UPDLOCK, HOLDLOCK)
            ON r.ApartmentId = s.ApartmentId
        WHERE s.ContractStatus <> 2
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.ApartmentHandovers h
              WHERE h.RentalContractId = r.RentalContractId
                AND h.HandoverType = 2
          )
    )
    BEGIN
        THROW 51011,
            'Apartment cannot be sold before the previous tenant returns it.',
            1;
    END;
END;
GO


/* A new rental cannot be created if the apartment has
   a non-cancelled sale contract. It also cannot have
   another rental contract without a return handover. */

CREATE OR ALTER TRIGGER dbo.TR_RentalContracts_CheckApartmentConflict
ON dbo.RentalContracts
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted r
        INNER JOIN dbo.SalesContracts s WITH (UPDLOCK, HOLDLOCK)
            ON s.ApartmentId = r.ApartmentId
        WHERE s.ContractStatus <> 2
    )
    BEGIN
        THROW 51012,
            'Apartment cannot be rented while a non-cancelled sale contract exists.',
            1;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM inserted r
        INNER JOIN dbo.RentalContracts old
            ON old.ApartmentId = r.ApartmentId
           AND old.RentalContractId <> r.RentalContractId
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.ApartmentHandovers h
            WHERE h.RentalContractId = old.RentalContractId
              AND h.HandoverType = 2
        )
    )
    BEGIN
        THROW 51013,
            'Apartment cannot have another rental before the previous tenant returns it.',
            1;
    END;
END;
GO


/* Handover must reference the same apartment as the contract.
   Return handover must follow delivery handover. */

CREATE OR ALTER TRIGGER dbo.TR_ApartmentHandovers_Validate
ON dbo.ApartmentHandovers
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted h
        INNER JOIN dbo.RentalContracts r
            ON r.RentalContractId = h.RentalContractId
        WHERE h.ApartmentId <> r.ApartmentId
    )
    BEGIN
        THROW 51014,
            'Handover apartment must match the rental contract apartment.',
            1;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM inserted h
        WHERE h.HandoverType = 2
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.ApartmentHandovers delivery
              WHERE delivery.RentalContractId = h.RentalContractId
                AND delivery.HandoverType = 1
          )
    )
    BEGIN
        THROW 51015,
            'Return handover requires a previous delivery handover.',
            1;
    END;
END;
GO















/* =========================================================
   Part 5 - Inventory Movement Validation
   ========================================================= */

/* A source line can create only one inventory movement. */

CREATE UNIQUE INDEX UX_InventoryMovements_Source
ON dbo.InventoryMovements (ReferenceType, ReferenceId);
GO


/* Movement type must match its source type and direction.
   1 = Purchase: incoming
   2 = Purchase Return: outgoing
   3 = Material Issue: outgoing
   4 = Reversal: either direction
*/

ALTER TABLE dbo.InventoryMovements
DROP CONSTRAINT CK_InventoryMovements_MovementType;
GO

ALTER TABLE dbo.InventoryMovements
ADD CONSTRAINT CK_InventoryMovements_MovementSource
CHECK
(
    (MovementType = 1 AND ReferenceType = 1 AND QuantityIn > 0 AND QuantityOut = 0)
    OR
    (MovementType = 2 AND ReferenceType = 2 AND QuantityOut > 0 AND QuantityIn = 0)
    OR
    (MovementType = 3 AND ReferenceType = 3 AND QuantityOut > 0 AND QuantityIn = 0)
    OR
    (MovementType = 4 AND ReferenceType = 4 AND
        (
            (QuantityIn > 0 AND QuantityOut = 0)
            OR
            (QuantityOut > 0 AND QuantityIn = 0)
        )
    )
);
GO


/* Returned quantity cannot exceed the original invoice line quantity.
   This trigger checks the total of all returns for each affected line. */

CREATE OR ALTER TRIGGER dbo.TR_PurchaseReturnItems_CheckQuantity
ON dbo.PurchaseReturnItems
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.PurchaseReturnItems r
        INNER JOIN dbo.PurchaseInvoiceItems pi
            ON pi.PurchaseInvoiceItemId = r.PurchaseInvoiceItemId
        INNER JOIN
        (
            SELECT DISTINCT PurchaseInvoiceItemId
            FROM inserted
        ) affected
            ON affected.PurchaseInvoiceItemId = r.PurchaseInvoiceItemId
        GROUP BY r.PurchaseInvoiceItemId, pi.Quantity
        HAVING SUM(r.Quantity) > pi.Quantity
    )
    BEGIN
        THROW 51016,
            'Returned quantity cannot exceed the original purchased quantity.',
            1;
    END;
END;
GO


/* Purchase invoice item and return item must refer to
   the same item. Supplier validation is handled separately. */

CREATE INDEX IX_PurchaseInvoiceItems_Item_Invoice
ON dbo.PurchaseInvoiceItems (ItemId, PurchaseInvoiceId);
GO


/* Useful stock lookup indexes. */

CREATE INDEX IX_ItemStockBalances_Quantity
ON dbo.ItemStockBalances (QuantityOnHand, ItemId);
GO













/* =========================================================
   Part 6 - Additional Indexes
   ========================================================= */

CREATE INDEX IX_SalesContracts_Status_Date
ON dbo.SalesContracts (ContractStatus, ContractDate);
GO

CREATE INDEX IX_RentalContracts_Status_EndDate
ON dbo.RentalContracts (ContractStatus, EndDate);
GO

CREATE INDEX IX_SaleInstallments_Contract_DueDate
ON dbo.SaleInstallments (SalesContractId, DueDate);
GO

CREATE INDEX IX_RentalInstallments_Contract_DueDate
ON dbo.RentalInstallments (RentalContractId, DueDate);
GO

CREATE INDEX IX_CustomerRefunds_SalesContract
ON dbo.CustomerRefunds (SalesContractId)
WHERE SalesContractId IS NOT NULL;
GO

CREATE INDEX IX_CustomerRefunds_RentalContract
ON dbo.CustomerRefunds (RentalContractId)
WHERE RentalContractId IS NOT NULL;
GO

CREATE INDEX IX_CustomerRefunds_DepositSettlement
ON dbo.CustomerRefunds (RentalDepositSettlementId)
WHERE RentalDepositSettlementId IS NOT NULL;
GO

CREATE INDEX IX_SupplierPaymentAllocations_Payment
ON dbo.SupplierPaymentAllocations (SupplierPaymentId);
GO

CREATE INDEX IX_PurchaseReturns_ReturnDate
ON dbo.PurchaseReturns (ReturnDate);
GO

CREATE INDEX IX_MaterialIssues_IssueDate
ON dbo.MaterialIssues (IssueDate);
GO
