SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactCalendarEvents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactCalendarEvents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactCalendarEvents] @IdContact INT
	,@AuthenticationToken VARCHAR(500)
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE ''
			END
		,@IdAppUser = IdAppUser
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE AuthenticationToken = @AuthenticationToken

	SELECT IdAgent = @IdAgent
		,IdCalendarEvent = a.IdCalendarEvent
		,IdEventType = a.IdEventType
		,IdEventStatus = a.IdEventStatus
		,Title = a.Title
		,[Description] = ISNULL(a.[Description], '')
		,IsPrivate = a.IsPrivate
		,IsAllDay = a.IsAllDay
		,StartDate = a.StartDate
		,EndDate = a.EndDate
		,IdLead = ISNULL(a.IdLead, 0)
		,LeadName = ISNULL(c.FirstName, '')+' '+ISNULL(c.LastName, '')
		,DateCreated = dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, a.DateCreated, NULL)
		,AllowUpdate = CASE 
			WHEN a.IdAppUser = @IdAppUser
				THEN 'Y'
			ELSE 'N'
			END
		,IdRecurringEvent = a.IdRecurringEvent
		,IdListing = a.IdListing
		,ListingTitle = f.Title
		,ExternalSyncId = ISNULL(a.ExternalSyncId, '')
		,DateModified = ISNULL(a.DateModified, '')
	FROM dbo.CalendarEvent a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
	LEFT JOIN dbo.RecordLookup f WITH (NOLOCK) ON a.IdListing = f.IdRecord
	WHERE c.IdContact = @IdContact
		AND (
			a.IdAppUser = @IdAppUser -- user's own event
			OR (
				a.IdAppUser IN (
					-- Company public event
					SELECT IdAppUser
					FROM dbo.AppUser WITH (NOLOCK)
					WHERE IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
							OR IdAccount = 0
							)
						AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar-public-events') = 1
					)
				AND a.IsPrivate = 'N'
				)
			)
		-- don't show deleted events
		AND a.IdEventStatus > 0
	ORDER BY a.StartDate
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactCalendarEvents
	TO [crm]
