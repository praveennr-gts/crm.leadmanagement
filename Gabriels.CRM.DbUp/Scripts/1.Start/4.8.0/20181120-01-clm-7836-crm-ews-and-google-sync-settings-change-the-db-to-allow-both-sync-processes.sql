INSERT INTO Contact_ExternalSync (
	Idcontact
	,ExternalSyncId
	,SyncProviderType
	)
SELECT IdContact
	,ExternalSyncId
	,1
FROM dbo.Contact a WITH (NOLOCK)
WHERE ISNULL(ExternalSyncId, '') <> ''
	AND Active = 1
	AND NOT EXISTS (
		SELECT 1
		FROM dbo.Contact_ExternalSync WITH (NOLOCK)
		WHERE IdContact = a.idcontact
		)
GO

INSERT INTO Calendar_ExternalSync (
	IdCalendar
	,ExternalSyncId
	,SyncProviderType
	)
SELECT IdCalendarEvent
	,ExternalSyncId
	,1
FROM dbo.CalendarEvent a WITH (NOLOCK)
WHERE IdEventStatus <> - 10
	AND IdAppUser IN (
		SELECT IdAppUser
		FROM AppUser_ExchangeSync WITH (NOLOCK)
		)
	AND ISNULL(ExternalSyncId, '') <> ''
	AND NOT EXISTS (
		SELECT IdCalendarEvent
		FROM Calendar_ExternalSync
		WHERE IdCalendarEvent = a.IdCalendarEvent
			AND SyncProviderType = 1
		)
GO

INSERT INTO Calendar_ExternalSync (
	IdCalendar
	,ExternalSyncId
	,SyncProviderType
	)
SELECT IdCalendarEvent
	,ExternalSyncId
	,2
FROM dbo.CalendarEvent a WITH (NOLOCK)
WHERE IdEventStatus <> - 10
	AND IdAppUser IN (
		SELECT IdAppUser
		FROM AppUser_GoogleSync WITH (NOLOCK)
		)
	AND ISNULL(ExternalSyncId, '') <> ''
	AND NOT EXISTS (
		SELECT IdCalendarEvent
		FROM Calendar_ExternalSync
		WHERE IdCalendarEvent = a.IdCalendarEvent
			AND SyncProviderType = 2
		)
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'ExternalSyncId'
		)
	ALTER TABLE Contact

DROP COLUMN ExternalSyncId
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Calendar'
			AND COLUMN_NAME = 'ExternalSyncId'
		)
	ALTER TABLE Calendar

DROP COLUMN ExternalSyncId
GO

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

