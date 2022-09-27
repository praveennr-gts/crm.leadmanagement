IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'UserActivateDeactivateLogs'
			AND COLUMN_NAME = 'LoggedInIdAppUserContext'
		)
BEGIN
	ALTER TABLE UserActivateDeactivateLogs ADD LoggedInIdAppUserContext INT NULL
END

