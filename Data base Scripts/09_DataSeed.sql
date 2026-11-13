
USE [RealEstateManagementDb];
GO

/* =========================================================
   1. Finishing Types
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.FinishingTypes WHERE Name = N'بدون تشطيب')
    INSERT INTO dbo.FinishingTypes (Name, Description, IsActive)
    VALUES (N'بدون تشطيب', N'الوحدة بدون أعمال تشطيب', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.FinishingTypes WHERE Name = N'نصف تشطيب')
    INSERT INTO dbo.FinishingTypes (Name, Description, IsActive)
    VALUES (N'نصف تشطيب', N'الوحدة بها أعمال نصف تشطيب', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.FinishingTypes WHERE Name = N'تشطيب كامل')
    INSERT INTO dbo.FinishingTypes (Name, Description, IsActive)
    VALUES (N'تشطيب كامل', N'الوحدة كاملة التشطيب', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.FinishingTypes WHERE Name = N'سوبر لوكس')
    INSERT INTO dbo.FinishingTypes (Name, Description, IsActive)
    VALUES (N'سوبر لوكس', N'تشطيب بمستوى سوبر لوكس', 1);
GO


/* =========================================================
   2. Item Categories
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'أسمنت')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'أسمنت', N'الأسمنت بأنواعه', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'حديد')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'حديد', N'حديد التسليح والمنتجات الحديدية', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'طوب ومباني')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'طوب ومباني', N'الطوب ومستلزمات البناء', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'جبس ومحارة')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'جبس ومحارة', N'الجبس ومواد المحارة', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'سباكة')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'سباكة', N'مستلزمات وأدوات السباكة', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'كهرباء')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'كهرباء', N'مستلزمات وأدوات الكهرباء', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'دهانات')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'دهانات', N'الدهانات ومستلزماتها', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'أدوات ومعدات')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'أدوات ومعدات', N'الأدوات والمعدات المستخدمة في العمل', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ItemCategories WHERE CategoryName = N'أخرى')
    INSERT INTO dbo.ItemCategories (CategoryName, Description, IsActive)
    VALUES (N'أخرى', N'أصناف متنوعة', 1);
GO


/* =========================================================
   3. Expense Categories
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategories WHERE CategoryName = N'أجور وعمالة')
    INSERT INTO dbo.ExpenseCategories (CategoryName, Description, IsActive)
    VALUES (N'أجور وعمالة', N'أجور العمال والمقاولين', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategories WHERE CategoryName = N'نقل ومواصلات')
    INSERT INTO dbo.ExpenseCategories (CategoryName, Description, IsActive)
    VALUES (N'نقل ومواصلات', N'تكاليف النقل والمواصلات', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategories WHERE CategoryName = N'معدات وصيانة')
    INSERT INTO dbo.ExpenseCategories (CategoryName, Description, IsActive)
    VALUES (N'معدات وصيانة', N'شراء وصيانة المعدات', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategories WHERE CategoryName = N'كهرباء ومياه')
    INSERT INTO dbo.ExpenseCategories (CategoryName, Description, IsActive)
    VALUES (N'كهرباء ومياه', N'فواتير الكهرباء والمياه', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategories WHERE CategoryName = N'رسوم وتراخيص')
    INSERT INTO dbo.ExpenseCategories (CategoryName, Description, IsActive)
    VALUES (N'رسوم وتراخيص', N'الرسوم الحكومية والتراخيص', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategories WHERE CategoryName = N'مصروفات إدارية')
    INSERT INTO dbo.ExpenseCategories (CategoryName, Description, IsActive)
    VALUES (N'مصروفات إدارية', N'المصروفات الإدارية والتشغيلية', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategories WHERE CategoryName = N'أخرى')
    INSERT INTO dbo.ExpenseCategories (CategoryName, Description, IsActive)
    VALUES (N'أخرى', N'مصروفات متنوعة', 1);
GO


/* =========================================================
   4. Other Income Categories
   ========================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.OtherIncomeCategories WHERE CategoryName = N'إيرادات متنوعة')
    INSERT INTO dbo.OtherIncomeCategories (CategoryName, Description, IsActive)
    VALUES (N'إيرادات متنوعة', N'إيرادات أخرى غير الإيجارات والمبيعات', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.OtherIncomeCategories WHERE CategoryName = N'تعويضات')
    INSERT INTO dbo.OtherIncomeCategories (CategoryName, Description, IsActive)
    VALUES (N'تعويضات', N'المبالغ المحصلة كتعويضات', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.OtherIncomeCategories WHERE CategoryName = N'أخرى')
    INSERT INTO dbo.OtherIncomeCategories (CategoryName, Description, IsActive)
    VALUES (N'أخرى', N'إيرادات متنوعة أخرى', 1);
GO


/* =========================================================
   5. Document Sequences
   SequenceYear = 0 means continuous numbering.
   Other years mean yearly numbering.
   ========================================================= */

DECLARE @CurrentYear SMALLINT = YEAR(GETDATE());

DECLARE @Sequences TABLE
(
    DocumentType NVARCHAR(30),
    SequenceYear SMALLINT
);

INSERT INTO @Sequences (DocumentType, SequenceYear)
VALUES
    (N'SALE', @CurrentYear),
    (N'RENT', @CurrentYear),
    (N'RCS', @CurrentYear),
    (N'RCP', @CurrentYear),
    (N'RRE', @CurrentYear),
    (N'RSD', @CurrentYear),
    (N'REFUND', @CurrentYear),
    (N'EXP', @CurrentYear),
    (N'OINC', @CurrentYear),
    (N'PUR', @CurrentYear),
    (N'PRET', @CurrentYear),
    (N'SPAY', @CurrentYear),
    (N'MISS', @CurrentYear);

INSERT INTO dbo.DocumentSequences
(
    DocumentType,
    SequenceYear,
    LastNumber,
    ModifiedAt
)
SELECT
    s.DocumentType,
    s.SequenceYear,
    0,
    SYSDATETIME()
FROM @Sequences s
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.DocumentSequences d
    WHERE d.DocumentType = s.DocumentType
      AND d.SequenceYear = s.SequenceYear
);
GO


/* =========================================================
   6. Verify Seed Data
   ========================================================= */

SELECT * FROM dbo.FinishingTypes ORDER BY FinishingTypeId;
SELECT * FROM dbo.ItemCategories ORDER BY ItemCategoryId;
SELECT * FROM dbo.UnitsOfMeasure ORDER BY UnitId;
SELECT * FROM dbo.ExpenseCategories ORDER BY ExpenseCategoryId;
SELECT * FROM dbo.OtherIncomeCategories ORDER BY OtherIncomeCategoryId;
SELECT * FROM dbo.DocumentSequences ORDER BY DocumentType, SequenceYear;
GO
