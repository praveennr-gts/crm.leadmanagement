IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'BrandingHeight'
		)
BEGIN
	EXEC sp_RENAME 'Configuration_Website_Settings.brandingHeight'
		,'BrandingHeight'
		,'COLUMN'
END
GO