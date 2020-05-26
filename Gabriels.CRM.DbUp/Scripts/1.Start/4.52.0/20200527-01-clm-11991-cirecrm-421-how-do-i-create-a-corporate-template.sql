IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'TemplateTheme'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN

	ALTER TABLE TemplateTheme ADD AccountHierarchy NVARCHAR(200)
END

GO


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_TemplateTheme_Website')
BEGIN

CREATE TABLE Configuration_TemplateTheme_Website(IdWebsite INT,IdTheme INT)

END
