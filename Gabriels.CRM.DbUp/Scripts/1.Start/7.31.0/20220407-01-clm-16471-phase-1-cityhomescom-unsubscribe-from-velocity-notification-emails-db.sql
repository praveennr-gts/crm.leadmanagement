IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Queue_EmailNotification'
			AND COLUMN_NAME = 'PublicAccessToken'
		)
BEGIN
	ALTER TABLE Queue_EmailNotification ADD [PublicAccessToken] [varchar] (500) NOT NULL DEFAULT(CAST(newid() AS VARCHAR(500))+'-Notification')
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_UnsubscribedNotifications'
		)
BEGIN
	CREATE TABLE dbo.[Configuration_UnsubscribedNotifications] (
		IdAppuser INT NOT NULL
		,IdNotificationType INT NOT NULL
		,[PublicAccessToken] [varchar] (500) NOT NULL
		,[DateCreated] [datetime] NOT NULL
		,[Source] [varchar](50) NULL
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_AgentsNewListings'
			AND COLUMN_NAME = 'IdAppuserContext'
		)
BEGIN
	ALTER TABLE Cache_AgentsNewListings ADD [IdAppuserContext] INT
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archieve_Cache_AgentsNewListings'
			AND COLUMN_NAME = 'IdAppuserContext'
		)
BEGIN
	ALTER TABLE Archieve_Cache_AgentsNewListings ADD [IdAppuserContext] INT
END
