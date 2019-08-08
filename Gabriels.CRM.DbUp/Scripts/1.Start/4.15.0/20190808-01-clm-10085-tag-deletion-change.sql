IF OBJECT_ID('Admin_ChangeTrackingEvents') IS NULL
	CREATE TABLE dbo.[Admin_ChangeTrackingEvents] (
		[EventId] INT IDENTITY(1, 1) PRIMARY KEY
		,[IdAppUser] INT NOT NULL
		,[TableName] VARCHAR(500) NOT NULL
		,[Id] INT NOT NULL
		,[Data] VARCHAR(MAX) NOT NULL
		,[Action] VARCHAR(50) NOT NULL
		,[DateCreated] DATETIME NOT NULL DEFAULT GETDATE()
		)
GO