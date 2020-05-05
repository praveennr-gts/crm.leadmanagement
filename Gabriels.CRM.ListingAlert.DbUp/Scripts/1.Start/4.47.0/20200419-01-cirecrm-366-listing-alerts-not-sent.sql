IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ListingSearchTemplates'
			AND COLUMN_NAME = 'IsDefault'
		)
BEGIN
	ALTER TABLE Configuration_ListingSearchTemplates ADD IsDefault BIT
END
GO
