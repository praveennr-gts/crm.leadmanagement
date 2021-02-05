SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetContactCalendarEvents] @IdContact INT
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdTeam NVARCHAR(400) = NULL
		
	DECLARE @IdAppUsers_Table TABLE (IdAppUser INT PRIMARY KEY)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE ''
			END
		,@IdAppUser = IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	--- TeamLeader Public Events
	SELECT @IdTeam = T.IdTeam
	FROM AppUser_Contexts AC
	INNER JOIN Team T ON AC.IdAccountGroup = T.IdAccountGroup
	INNER JOIN TeamAgentAssociation TA ON T.IdTeam = TA.IdTeam
		AND AC.IdAgent = TA.IdAgent
	WHERE AC.IdAppUserContext = @IdAppUserContext
		AND AC.IdAccountGroup = @IdAccountGroup
		AND T.Active = 'Y'

	IF ISNULL(@IdTeam, '') <> ''
	BEGIN
		INSERT INTO @IdAppUsers_Table (IdAppUser)
		SELECT AC.IdAppuser
		FROM dbo.AppUser_Contexts AC WITH (NOLOCK)
		INNER JOIN TeamAgentAssociation TA ON AC.IdAgent = TA.IdAgent
		WHERE TA.IdTeam = @IdTeam
			AND TA.IsTeamLeader = 'Y'
	END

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
		,LeadName = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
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
					SELECT AC.IdAppUser
					FROM dbo.AppUser_Contexts AC WITH (NOLOCK)
					INNER JOIN AppUser_Context_Roles cr WITH (NOLOCK) ON AC.IdAppUserContext = cr.IdAppUserContext
					INNER JOIN Roles r ON cr.IdRole = r.IdRole
					WHERE IdAccountGroup = @IdAccountGroup
						AND IsDefault = 1
						AND (
							IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
							OR IdAccount = 0
							)
						AND dbo.udf_IsUserAuthorizedByContext(AC.IdAppUserContext, 'view-calendar-public-events') = 1
						AND r.RoleName <> 'Team Leader'
					)
				AND a.IsPrivate = 'N'
				)
			OR (
				a.IdAppUser IN (
					SELECT IdAppuser
					FROM @IdAppUsers_Table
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