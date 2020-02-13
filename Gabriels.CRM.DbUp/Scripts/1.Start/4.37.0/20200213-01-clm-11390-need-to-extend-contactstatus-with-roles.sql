
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ContactStatus_Role'
		)
	CREATE TABLE Configuration_ContactStatus_Role (
		IdContactStatus INT
		,IdRole INT
		)