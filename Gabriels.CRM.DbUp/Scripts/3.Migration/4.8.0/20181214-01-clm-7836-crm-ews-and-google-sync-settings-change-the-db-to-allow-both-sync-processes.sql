IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'ExternalSyncId'
		)
Begin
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
End

GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'CalendarEvent'
			AND COLUMN_NAME = 'ExternalSyncId'
		)
Begin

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
END
