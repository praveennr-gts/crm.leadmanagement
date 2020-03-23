IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplateToken
		WHERE Token = 'TeamName'
		)
BEGIN
	INSERT INTO EmailTemplateToken (
		Token
		,[Description]
		)
	SELECT 'TeamName'
		,'Agent Team Name'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_Agent'
			AND COLUMN_NAME = 'TeamName'
		)
BEGIN
	ALTER TABLE Cache_Agent ADD TeamName VARCHAR(500)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_Agent_ContactInfo'
			AND COLUMN_NAME = 'TeamName'
		)
BEGIN
	ALTER TABLE Cache_Agent_ContactInfo ADD TeamName VARCHAR(500)
END
GO
