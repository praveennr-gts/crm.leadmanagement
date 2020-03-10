IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_UnsubscribedEmails'
			AND COLUMN_NAME = 'Source'
		)
BEGIN
	ALTER TABLE Configuration_UnsubscribedEmails ADD [Source] VARCHAR(50)

	EXEC ('UPDATE Configuration_UnsubscribedEmails SET [Source] = ''Email Link''')
END
GO
