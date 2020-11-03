IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'BrandingHeight'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings

	ALTER COLUMN BrandingHeight INT
END
GO