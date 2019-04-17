SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessExchangeCalendarEvent') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessExchangeCalendarEvent
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessExchangeCalendarEvent] @AuthenticationToken VARCHAR(200) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	SELECT CASE 
			WHEN au.RecordType = 2
				THEN au.IdRecord
			ELSE ''
			END AS 'IdAgent'
		,[dbo].[udf_CRM_GetPrimaryAccount](au.IdAccountGroup, au.IdAccount) AS IdAccount
		,au.IdAccountGroup
		,IdCalendarEvent
		,IdEventType
		,IdEventStatus
		,a.Title
		,Description
		,IsPrivate
		,IsAllDay
		,CONVERT(VARCHAR, StartDate, 20) AS StartDate
		,CONVERT(VARCHAR, EndDate, 20) AS EndDate
		,a.IdLead
		,ISNULL(c.NAME, '') AS LeadName
		,CONVERT(VARCHAR, a.DateCreated, 20) AS DateCreated
		,au.AuthenticationToken
		,ag.ExchangeSyncAccessToken AS Email
		,ag.ExchangeSyncRefreshToken
		,ag.ExchangeSyncIdCalendar
		,ag.ExchangeServerSyncIdCalendar
		,ISNULL(ce.ExternalSyncId, '') AS ExternalSyncId
		,ISNULL(a.DateModified, '') AS DateModified
	FROM dbo.CalendarEvent a WITH (NOLOCK)
	INNER JOIN dbo.AppUser au WITH (NOLOCK) ON a.IdAppUser = au.IdAppUser
	INNER JOIN dbo.AppUser_ExchangeSync ag WITH (NOLOCK) ON au.IdAppUser = ag.IdAppUser
	LEFT JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	LEFT JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
	LEFT JOIN dbo.Calendar_ExternalSync ce WITH (NOLOCK) ON a.IdCalendarEvent = ce.IdCalendar
		AND ce.SyncProviderType = @SyncProviderType
	WHERE (
			(
				@SyncProviderType = 1
				AND ag.ExchangeSyncEnabled = 1
				)
			OR (
				ag.ExchangeServerSyncEnabled = 1
				AND @SyncProviderType = 3
				)
			)
		AND (
			(
				@SyncProviderType = 1
				AND ag.ExchangeSyncIdCalendar <> ''
				)
			OR (
				@SyncProviderType = 3
				AND ag.ExchangeServerSyncIdCalendar <> ''
				)
			)
		AND au.AuthenticationToken = ISNULL(@AuthenticationToken, au.AuthenticationToken)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessExchangeCalendarEvent
	TO [crm]