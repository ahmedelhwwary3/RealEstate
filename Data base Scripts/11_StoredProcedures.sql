
USE [RealEstateManagementDb];
GO

/* =========================================================
   1. All Tables
   ========================================================= */

SELECT
    s.name AS SchemaName,
    t.name AS TableName,
    t.create_date AS CreatedAt
FROM sys.tables t
INNER JOIN sys.schemas s ON s.schema_id = t.schema_id
ORDER BY t.name;
GO


/* =========================================================
   2. All Columns
   ========================================================= */

SELECT
    t.name AS TableName,
    c.column_id AS ColumnOrder,
    c.name AS ColumnName,
    ty.name AS DataType,
    c.max_length AS MaxLength,
    c.precision AS NumericPrecision,
    c.scale AS NumericScale,
    c.is_nullable AS IsNullable,
    dc.definition AS DefaultValue
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
INNER JOIN sys.types ty
    ON ty.user_type_id = c.user_type_id
LEFT JOIN sys.default_constraints dc
    ON dc.object_id = c.default_object_id
ORDER BY t.name, c.column_id;
GO


/* =========================================================
   3. Foreign Keys
   ========================================================= */

SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS SourceTable,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS SourceColumn,
    OBJECT_NAME(fk.referenced_object_id) AS TargetTable,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS TargetColumn,
    fk.is_disabled AS IsDisabled
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc
    ON fkc.constraint_object_id = fk.object_id
ORDER BY SourceTable, ForeignKeyName;
GO


/* =========================================================
   4. Check Constraints
   ========================================================= */

SELECT
    t.name AS TableName,
    cc.name AS ConstraintName,
    cc.definition AS ConstraintDefinition,
    cc.is_disabled AS IsDisabled
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
ORDER BY t.name, cc.name;
GO


/* =========================================================
   5. Unique and Regular Indexes
   ========================================================= */

SELECT
    t.name AS TableName,
    i.name AS IndexName,
    i.is_unique AS IsUnique,
    i.is_primary_key AS IsPrimaryKey,
    i.filter_definition AS FilterDefinition,
    STRING_AGG(c.name, ', ') AS IndexedColumns
FROM sys.indexes i
INNER JOIN sys.tables t
    ON t.object_id = i.object_id
INNER JOIN sys.index_columns ic
    ON ic.object_id = i.object_id
   AND ic.index_id = i.index_id
INNER JOIN sys.columns c
    ON c.object_id = ic.object_id
   AND c.column_id = ic.column_id
WHERE i.type > 0
  AND ic.key_ordinal > 0
GROUP BY
    t.name,
    i.name,
    i.is_unique,
    i.is_primary_key,
    i.filter_definition
ORDER BY t.name, i.name;
GO


/* =========================================================
   6. Views
   ========================================================= */

SELECT
    v.name AS ViewName,
    OBJECTPROPERTY(v.object_id, 'IsSchemaBound') AS IsSchemaBound,
    OBJECTPROPERTY(v.object_id, 'IsEncrypted') AS IsEncrypted
FROM sys.views v
ORDER BY v.name;
GO


/* =========================================================
   7. Invalid Views
   ========================================================= */

SELECT
    v.name AS ViewName,
    d.referenced_entity_name AS ReferencedObject,
    d.referenced_minor_name AS ReferencedColumn
FROM sys.views v
CROSS APPLY sys.dm_sql_referenced_entities
(
    QUOTENAME(OBJECT_SCHEMA_NAME(v.object_id)) + N'.' + QUOTENAME(v.name),
    'OBJECT'
) d
WHERE d.referenced_id IS NULL;
GO


/* =========================================================
   8. Triggers
   ========================================================= */

SELECT
    t.name AS TriggerName,
    OBJECT_NAME(t.parent_id) AS ParentTable,
    t.is_disabled AS IsDisabled
FROM sys.triggers t
WHERE t.parent_class = 1
ORDER BY ParentTable, TriggerName;
GO


/* =========================================================
   9. Objects With Compilation Errors
   ========================================================= */

SELECT
    OBJECT_NAME(d.referencing_id) AS ObjectName,
    o.type_desc AS ObjectType,
    d.referenced_entity_name AS ReferencedObject,
    d.referenced_minor_name AS ReferencedColumn
FROM sys.sql_expression_dependencies d
INNER JOIN sys.objects o
    ON o.object_id = d.referencing_id
WHERE d.referenced_id IS NULL
  AND o.is_ms_shipped = 0
ORDER BY ObjectName;
GO


/* =========================================================
   10. Database Integrity Check
   ========================================================= */

DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO
