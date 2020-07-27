IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'MkListingAutomation_Templates'
			AND COLUMN_NAME = 'TemplateType'
		)
BEGIN
	ALTER TABLE MkListingAutomation_Templates ADD TemplateType INT
END

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'MkListingAutomation_Templates'
			AND COLUMN_NAME = 'IdTemplate'
		)
BEGIN
	ALTER TABLE MkListingAutomation_Templates ADD IdTemplate INT
END

GO
