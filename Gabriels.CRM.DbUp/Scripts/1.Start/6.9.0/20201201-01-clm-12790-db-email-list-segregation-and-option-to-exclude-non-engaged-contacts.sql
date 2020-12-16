IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_UnengagedContacts'
		)
BEGIN
	CREATE TABLE Configuration_UnengagedContacts (
		IdWebsite INT
		,NoOfUnopenedEmails INT
		,NoOfDays INT
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Log_EngagedContacts'
		)
BEGIN
	CREATE TABLE Log_EngagedContacts (
		IdWebsite INT
		,IdContact INT
		,DateCreated DATETIME
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'Unengaged'
		)
BEGIN
	ALTER TABLE Contact ADD Unengaged BIT

	ALTER TABLE Contact ADD CONSTRAINT DF_Contact_Unengaged DEFAULT 0
	FOR Unengaged
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Queue_DripEmail'
			AND COLUMN_NAME = 'ExcludeUnengagedContacts'
		)
BEGIN
	ALTER TABLE Queue_DripEmail ADD ExcludeUnengagedContacts BIT

	ALTER TABLE Queue_DripEmail ADD CONSTRAINT DF_Queue_DripEmail_ExcludeUnengagedContacts DEFAULT 0
	FOR ExcludeUnengagedContacts
END
GO
