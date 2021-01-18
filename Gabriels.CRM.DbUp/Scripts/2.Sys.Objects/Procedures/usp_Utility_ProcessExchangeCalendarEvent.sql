SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_ProcessExchangeCalendarEvent] @AuthenticationToken VARCHAR(200) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	SELECT CASE 
			WHEN au.RecordType = 2
				THEN au.IdAgent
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
		,ISNULL(c.Firstname,'')+' '+ISNULL(c.LastName,'') AS LeadName
		,CONVERT(VARCHAR, a.DateCreated, 20) AS DateCreated
		,ISNULL(ce.ExternalSyncId, '') AS ExternalSyncId
		,ISNULL(a.DateModified, '') AS DateModified
	FROM dbo.CalendarEvent a WITH (NOLOCK)
	INNER JOIN dbo.vw_AppUser_AppUserContexts au WITH (NOLOCK) ON a.IdAppUser = au.IdAppUser
		AND DefaultContext = 1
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
		AND a.IsPrivate = 'Y'
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessExchangeCalendarEvent
	TO [crm]
	