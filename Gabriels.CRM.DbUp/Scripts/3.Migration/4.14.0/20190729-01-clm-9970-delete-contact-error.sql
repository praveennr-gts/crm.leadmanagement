DECLARE @Constraint VARCHAR(400)
	,@SQL VARCHAR(4000)

IF EXISTS (
		SELECT OBJECT_NAME(f.parent_object_id) TableName
			,COL_NAME(fc.parent_object_id, fc.parent_column_id) ColName
		FROM sys.foreign_keys AS f
		INNER JOIN sys.foreign_key_columns AS fc ON f.OBJECT_ID = fc.constraint_object_id
		INNER JOIN sys.tables t ON t.OBJECT_ID = fc.referenced_object_id
		WHERE OBJECT_NAME(f.referenced_object_id) = 'LeadStatus'
			AND OBJECT_NAME(f.parent_object_id) = 'Lead'
			AND COL_NAME(fc.parent_object_id, fc.parent_column_id) = 'IdLeadStatus'
		)
BEGIN
	SELECT @Constraint = f.[name]
	FROM sys.foreign_keys AS f
	INNER JOIN sys.foreign_key_columns AS fc ON f.OBJECT_ID = fc.constraint_object_id
	INNER JOIN sys.tables t ON t.OBJECT_ID = fc.referenced_object_id
	WHERE OBJECT_NAME(f.referenced_object_id) = 'LeadStatus'
		AND OBJECT_NAME(f.parent_object_id) = 'ContactPreference'
		AND COL_NAME(fc.parent_object_id, fc.parent_column_id) = 'IdLeadStatus'

	SET @SQL = 'ALTER TABLE [Lead] DROP CONSTRAINT ' + @Constraint

	EXEC (@SQL)
END

IF EXISTS (
		SELECT OBJECT_NAME(f.parent_object_id) TableName
			,COL_NAME(fc.parent_object_id, fc.parent_column_id) ColName
		FROM sys.foreign_keys AS f
		INNER JOIN sys.foreign_key_columns AS fc ON f.OBJECT_ID = fc.constraint_object_id
		INNER JOIN sys.tables t ON t.OBJECT_ID = fc.referenced_object_id
		WHERE OBJECT_NAME(f.referenced_object_id) = 'LeadStatus'
			AND OBJECT_NAME(f.parent_object_id) = 'ContactPreference'
			AND COL_NAME(fc.parent_object_id, fc.parent_column_id) = 'IdLeadStatus'
		)
BEGIN
	SELECT @Constraint = f.[name]
	FROM sys.foreign_keys AS f
	INNER JOIN sys.foreign_key_columns AS fc ON f.OBJECT_ID = fc.constraint_object_id
	INNER JOIN sys.tables t ON t.OBJECT_ID = fc.referenced_object_id
	WHERE OBJECT_NAME(f.referenced_object_id) = 'LeadStatus'
		AND OBJECT_NAME(f.parent_object_id) = 'ContactPreference'
		AND COL_NAME(fc.parent_object_id, fc.parent_column_id) = 'IdLeadStatus'

	SET @SQL = 'ALTER TABLE [ContactPreference] DROP CONSTRAINT ' + @Constraint

	EXEC (@SQL)
END