IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact_ExternalSync'
		)
	CREATE TABLE [dbo].[Contact_ExternalSync] (
		[Idcontact] [int] NULL
		,[ExternalSyncId] [varchar](200) NULL
		,[SyncProviderType] [int] NULL
		) ON [PRIMARY]
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Calendar_ExternalSync'
		)
	CREATE TABLE [dbo].[Calendar_ExternalSync] (
		[IdCalendar] [int] NULL
		,[ExternalSyncId] [varchar](200) NULL
		,[SyncProviderType] [int] NULL
		) ON [PRIMARY]
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_GoogleSync'
			AND COLUMN_NAME = 'GoogleSyncCalendarLastSyncTimeStamp'
		)
	ALTER TABLE AppUser_GoogleSync ADD GoogleSyncCalendarLastSyncTimeStamp DATETIME
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_GoogleSync'
			AND COLUMN_NAME = 'DateCreated'
		)
	ALTER TABLE AppUser_GoogleSync ADD DateCreated DATETIME
GO

IF NOT EXISTS (
		SELECT 1
		FROM sys.types
		WHERE is_table_type = 1
			AND NAME = 'SyncCalendarEventDataTVP'
		)
	CREATE TYPE [dbo].[SyncCalendarEventDataTVP] AS TABLE (
		[Action] [varchar](20) NOT NULL
		,[ExternalSyncId] [varchar](200) NOT NULL
		,[IdCalendarEvent] [int] NULL
		,[DateModified] [datetime] NOT NULL
		,[Title] [varchar](500) NULL
		,[Description] [varchar](max) NULL
		,[IsAllDay] [bit] NULL
		,[ISPrivate] [bit] NULL
		,[StartDate] [datetime] NULL
		,[EndDate] [datetime] NULL
		,[IdEventType] [int] NULL
		)
GO

