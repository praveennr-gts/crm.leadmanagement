SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessGoogleCalendarEvent') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessGoogleCalendarEvent
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessGoogleCalendarEvent] @AuthenticationToken VARCHAR(200) = NULL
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
		,ISNULL(c.Firstname, '') + ' ' + ISNULL(c.LastName, '') AS LeadName
		,
		--a.IdContact ,
		--ISNULL(d.FirstName,'')+' '+ISNULL(d.LastName,'') AS ContactName,
		CONVERT(VARCHAR, a.DateCreated, 20) AS DateCreated
		,au.AuthenticationToken
		,ag.GoogleSyncAccessToken
		,ag.GoogleSyncIdCalendar
		,ISNULL(a.ExternalSyncId, '') AS ExternalSyncId
		,ISNULL(a.DateModified, '') AS DateModified
	FROM dbo.CalendarEvent a
	INNER JOIN dbo.vw_AppUser_AppUserContexts au ON a.IdAppUser = au.IdAppUser
	INNER JOIN dbo.AppUser_GoogleSync ag ON au.IdAppUser = ag.IdAppUser
	LEFT JOIN dbo.Lead b ON a.IdLead = b.IdLead
	LEFT JOIN dbo.Contact c ON b.IdContact = c.IdContact
	--LEFT JOIN dbo.Contact d ON a.IdContact = d.IdContact
	WHERE ag.GoogleSyncEnabled = 'Y'
		AND ag.GoogleSyncExpirationDate > GETDATE()
		AND ag.GoogleSyncIdCalendar <> ''
		AND au.AuthenticationToken = ISNULL(@AuthenticationToken, au.AuthenticationToken)
		AND au.DefaultContext = 1
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessGoogleCalendarEvent
	TO [crm]