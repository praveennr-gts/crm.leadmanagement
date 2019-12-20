UPDATE EmailTemplate
SET IsShared = CASE 
		WHEN CAST(IsShared AS VARCHAR) = 'Y'
			THEN 1
		ELSE CASE 
				WHEN CAST(IsShared AS VARCHAR) = 'N'
					THEN 0
				ELSE IsShared
				END
		END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM sys.all_columns c
		JOIN sys.tables t ON t.object_id = c.object_id
		JOIN sys.schemas s ON s.schema_id = t.schema_id
		JOIN sys.default_constraints d ON c.default_object_id = d.object_id
		WHERE t.[name] = 'EmailTemplate'
			AND c.[name] = 'IsShared'
			AND d.[name] = 'DF_EmailTemplate_IsShared'
		)
BEGIN
	ALTER TABLE EmailTemplate

	DROP CONSTRAINT DF_EmailTemplate_IsShared
END
GO

ALTER TABLE EmailTemplate

ALTER COLUMN IsShared BIT
GO

ALTER TABLE EmailTemplate ADD CONSTRAINT DF_EmailTemplate_IsShared DEFAULT 0
FOR IsShared
GO
