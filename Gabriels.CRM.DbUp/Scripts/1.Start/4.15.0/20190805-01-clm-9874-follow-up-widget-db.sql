IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE COLUMN_NAME = 'Configuration'
			AND TABLE_NAME = 'Configuration_FollowUpLead'
		)
BEGIN
	ALTER TABLE Configuration_FollowUpLead ADD [Configuration] [VARCHAR] (MAX) NULL
END
GO