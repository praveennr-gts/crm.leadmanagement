SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetLeadActivities] @IdLead INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@AgentMarketingRole INT
		,@CheckForAgentMarketingRole BIT = 0
		,@LeadIdRole INT

	SELECT @IdWebsite = c.IdWebsite
	FROM Lead a WITH (NOLOCK)
	INNER JOIN Contact b WITH (NOLOCK) ON a.Idcontact = b.Idcontact
	INNER JOIN Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE IdLead = @IdLead

	SELECT @AgentMarketingRole = IdRole
	FROM Roles
	WHERE IdWebsite = @IdWebsite
		AND RoleName = 'Agent - Marketing'

	SET @LeadIdRole = (
			SELECT DISTINCT TOP 1 d.IdRole
			FROM Contact a WITH (NOLOCK)
			INNER JOIN Lead b WITH (NOLOCK) ON a.Idcontact = b.Idcontact
			INNER JOIN vw_AppUser_AppUserContexts c WITH (NOLOCK) ON a.IdAgent = c.IdAgent
			INNER JOIN AppUser_Context_Roles d WITH (NOLOCK) ON c.IdAppUserContext = d.IdAppUserContext
			WHERE b.IdLead = @IdLead
			AND c.ActiveContext = 1
			)

	IF (@AgentMarketingRole = @LeadIdRole)
	BEGIN
		SET @CheckForAgentMarketingRole = 1
	END;

	WITH CTE
	AS (
		SELECT IdLeadActivity = a.IdLeadActivity
			,ActivityDescription = at.[Description]
			,IdLead = a.IdLead
			,ActivityType = a.ActivityType
			,IdAgent = a.IdAgent
			,AgentName = ca.AgentNameFirst + ' ' + ca.AgentNameLast
			,IdRecord = a.IdRecord
			,DateCreated = a.DateCreated
			,Comments = a.Comments
			,IdContact = a.IdContact
			,IdCampaignEmail = CASE 
				WHEN a.ActivityType = 1160
					THEN 0
				ELSE a.IdCampaignEmail
				END
			,ValidationStatus = CASE b.ValidationStatus
				WHEN 1
					THEN 'OPENED'
				WHEN 10
					THEN 'CLICKED'
				ELSE ''
				END
			,IdDripEmail = ISNULL(b.IdDripEmail, 0)
			,ActivityDoneBy = CASE 
				WHEN ap.IdAppUser IS NULL
					AND ISNULL(a.IdAgent, '') = ''
					THEN 'Admin'
				WHEN ap.IdAppUser IS NULL
					AND ISNULL(a.IdAgent, '') <> ''
					THEN 'Agent'
				ELSE ap.FirstName + ' ' + ap.LastName
				END
			,HasEmailPreviewData = CASE 
				WHEN a.IdCampaignEmail IS NOT NULL
					AND a.ActivityType <> 1160
					THEN 1
				ELSE 0
				END
			,AllowsReply = CASE 
				WHEN a.ActivityType = 1150
					AND L.IdNotificationEmail_Reply IS NULL
					THEN 1
				ELSE 0
				END
		FROM dbo.LeadActivity a
		LEFT JOIN RequestLeadUpdateActivityLog L WITH (NOLOCK) ON L.IdLeadActivity = A.IdLeadActivity
		LEFT JOIN dbo.CampaignEmail b WITH (NOLOCK) ON a.IdCampaignEmail = b.IdCampaignEmail
		INNER JOIN dbo.Lead c WITH (NOLOCK) ON a.IdLead = c.IdLead
		INNER JOIN dbo.Contact d WITH (NOLOCK) ON c.IdContact = d.IdContact
		LEFT JOIN dbo.AppUser ap WITH (NOLOCK) ON ap.IdAppUser = a.IdAppUser
		INNER JOIN dbo.ActivityType at WITH (NOLOCK) ON a.ActivityType = at.ActivityType
		LEFT JOIN dbo.Cache_Agent ca WITH (NOLOCK) ON a.IdAgent = ca.IdAgent
			AND ca.IdWebsite = @IdWebsite
		WHERE a.IdLead = @IdLead
			AND a.ActivityType <> 30
		)
	SELECT *
	INTO #LeadActivities
	FROM CTE

	IF (@CheckForAgentMarketingRole = 1)
	BEGIN
		SELECT *
		FROM #LeadActivities
		WHERE ValidationStatus = 'OPENED'
		ORDER BY DateCreated DESC
	END
	ELSE
	BEGIN
		SELECT *
		FROM #LeadActivities
		ORDER BY DateCreated DESC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadActivities
	TO [crm]