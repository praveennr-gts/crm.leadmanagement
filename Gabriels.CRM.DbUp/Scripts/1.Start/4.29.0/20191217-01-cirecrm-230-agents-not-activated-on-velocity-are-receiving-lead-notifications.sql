IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'LeadNotificationForNonRegisteredAgents'
		)
	ALTER TABLE Configuration_Website_Settings ADD LeadNotificationForNonRegisteredAgents BIT
GO



