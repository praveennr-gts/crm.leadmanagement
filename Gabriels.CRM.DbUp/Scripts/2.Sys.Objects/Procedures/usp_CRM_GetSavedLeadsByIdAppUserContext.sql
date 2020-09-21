SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetSavedLeadsByIdAppUserContext') IS NOT NULL
    DROP PROCEDURE usp_CRM_GetSavedLeadsByIdAppUserContext
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetSavedLeadsByIdAppUserContext]
	@IdAppUserContext INT,
	@IdLeads VARCHAR(MAX) = NULL
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @IdAgent VARCHAR(30),
		@IdAccountGroup INT,
		@IdAccount INT,
		@AllowBrokerAccessAgentLeads CHAR(1) = 'N'

	SELECT 
		@IdAccountGroup = IdAccountGroup,
		@IdAccount = IdAccount,
		@IdAgent = CASE 
						WHEN RecordType > 2 
							THEN NULL 
						ELSE IdAgent 
					END
	FROM dbo.vw_AppUser_AppUserContexts
	Where IdAppUserContext = @IdAppUserContext


	SELECT 
		IdAgent 
	INTO #Cache_AgentTeamIdAgents
	FROM dbo.TeamAgentAssociation WITH(NOLOCK)
	WHERE IdTeam IN (
		SELECT 
			a.IdTeam 
		FROM dbo.TeamAgentAssociation a  WITH(NOLOCK)
			INNER JOIN dbo.Team b  WITH(NOLOCK) 
				ON a.IdTeam = b.IdTeam
		WHERE a.IdAgent = @IdAgent 
			AND a.IsTeamLeader = 'Y' 
			AND b.IdAccountGroup = @IdAccountGroup --Assume IdAgent is unique for same IdAccountGroup
	)

	IF @IdLeads IS NULL
	BEGIN	
		SELECT
			IdLead				= a.IdLead, 
			IdContact			= ct.IdContact,
			Name				= LTRIM(ISNULL(ct.FirstName, '') + ' ' + ISNULL(ct.LastName, '')),
			Email				= ct.Email,
			IdLeadStatus		= a.IdLeadStatus,
			IdLeadType			= a.IdLeadType,
			IdEmailPreference	= ct.[SubscribedToEmails],
			ContactFlag			= ISNULL(ct.ContactFlag,''),
			IdAgent				= ISNULL(ct.IdAgent,'')
		FROM Lead a  WITH(NOLOCK)
			INNER JOIN dbo.Contact ct  WITH(NOLOCK)
				ON a.IdContact = ct.IdContact
		WHERE (
			ct.IdAgent=ISNULL(@IdAgent,ct.IdAgent)
			OR (a.LeadFlag='Company Lead' AND @IdAgent IS NULL AND @IdAccountGroup=530)
			OR ct.IdAgent IN (SELECT IdAgent FROM #Cache_AgentTeamIdAgents)
			)
			AND (ct.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount) OR @IdAccount = 0)
			AND ct.IdAccountGroup = @IdAccountGroup
			AND a.IdLeadStatus > 0
			AND ct.Active = 1
		ORDER BY Name ASC
	END
	ELSE
	BEGIN
		SELECT
			IdLead				= a.IdLead, 
			IdContact			= ct.IdContact,
			Name				= LTRIM(ISNULL(ct.FirstName, '') + ' ' + ISNULL(ct.LastName, '')),
			Email				= ct.Email,
			IdLeadStatus		= a.IdLeadStatus,
			IdLeadType			= a.IdLeadType,
			IdEmailPreference	= ct.SubscribedToEmails,
			ContactFlag			= ISNULL(ct.ContactFlag,''),
			IdAgent				= ISNULL(ct.IdAgent,'')
		FROM Lead a  WITH(NOLOCK)
			INNER JOIN dbo.Contact ct  WITH(NOLOCK)
				ON a.IdContact = ct.IdContact
		WHERE (
			ct.IdAgent=ISNULL(@IdAgent,ct.IdAgent)
			OR (a.LeadFlag='Company Lead' AND @IdAgent IS NULL AND @IdAccountGroup=530)
			OR ct.IdAgent IN (SELECT IdAgent FROM #Cache_AgentTeamIdAgents)
			)
			AND (ct.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount) OR @IdAccount = 0)
			AND ct.IdAccountGroup = @IdAccountGroup
			AND a.IdLead IN (SELECT Value FROM dbo.Split(@IdLeads,',')) AND a.IdLeadStatus > 0
			AND ct.Active = 1
	END	

END

GO

GRANT EXEC 
	ON [dbo].usp_CRM_GetSavedLeadsByIdAppUserContext 
	TO [crm]
