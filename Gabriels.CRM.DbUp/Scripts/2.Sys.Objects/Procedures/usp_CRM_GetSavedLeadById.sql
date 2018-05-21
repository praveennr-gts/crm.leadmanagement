SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetSavedLeadById') IS NOT NULL
    DROP PROCEDURE usp_CRM_GetSavedLeadById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetSavedLeadById]
	@IdLead INT,
	@AuthenticationToken VARCHAR(500) = NULL
AS 
BEGIN

	--08/21/15: Adjust LastActive & DateCreated with UTC offset for display


	-------------------------------------------------------------------------------------------------------------------------
	-- Temp Variables
	-------------------------------------------------------------------------------------------------------------------------
	
	DECLARE @IdAccount INT,
			@IdAccountGroup INT,
			@IdAgent VARCHAR(50),
			@RoutingMode INT,
			@VerificationCode VARCHAR(4000),
			@LatestNotifiedAgent VARCHAR(50),
			@RoutingAgents VARCHAR(4000),
			@IdWebsite INT


	-------------------------------------------------------------------------------------------------------------------------
	-- User Details & Validations
	-------------------------------------------------------------------------------------------------------------------------

	SELECT
		@IdAccount			= IdAccount,
		@IdAccountGroup		= IdAccountGroup,
		@IdAgent			= CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END
	FROM dbo.AppUser WITH(NOLOCK)
	WHERE AuthenticationToken = @AuthenticationToken


	SELECT @IdWebsite=IdWebsite FROM dbo.Cache_ParentAccounts  WITH(NOLOCK) WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@IdAccount


	IF Exists(SELECT 1 FROM dbo.TeamAgentAssociation a  WITH(NOLOCK)
		INNER JOIN dbo.Team b  WITH(NOLOCK) ON a.IdTeam = b.IdTeam
		WHERE a.IdAgent = @IdAgent AND a.IsTeamLeader = 'Y' 
		AND b.IdAccountGroup = @IdAccountGroup)
	SET @IdAgent = NULL

	
	SELECT IdAgent INTO #Cache_AgentTeamIdAgents
	FROM dbo.TeamAgentAssociation  WITH(NOLOCK)
	WHERE IdTeam IN (
		SELECT a.IdTeam FROM dbo.TeamAgentAssociation a  WITH(NOLOCK)
		INNER JOIN dbo.Team b  WITH(NOLOCK) ON a.IdTeam = b.IdTeam
		WHERE a.IdAgent = @IdAgent AND a.IsTeamLeader = 'Y' 
		AND b.IdAccountGroup = @IdAccountGroup --Assume IdAgent is unique for same IdAccountGroup
	)	

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)


	-------------------------------------------------------------------------------------------------------------------------
	-- Lead Routing Details
	-------------------------------------------------------------------------------------------------------------------------
	
	SELECT
		@RoutingMode = RoutingMode
	FROM dbo.Configuration_LeadRouting  WITH(NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
	
	
	SELECT
		@LatestNotifiedAgent	= LatestNotifiedAgent,
		@VerificationCode		= VerificationCode
	FROM dbo.Process_LeadRouting  WITH(NOLOCK)
	WHERE IdLead = @IdLead
	
	
	IF @RoutingMode = 1
		BEGIN
			SELECT @RoutingAgents = STUFF((SELECT ',' + b.IdAgent
											FROM dbo.Team a  WITH(NOLOCK)
												INNER JOIN dbo.TeamAgentAssociation b WITH(NOLOCK)
													ON a.IdTeam = b.IdTeam
												INNER JOIN dbo.AppUser c  WITH(NOLOCK)
													ON a.IdAccountGroup = c.IdAccountGroup AND a.IdAccount = c.IdAccount AND b.IdAgent = c.IdRecord
											WHERE a.IdTeam = @LatestNotifiedAgent
												AND c.RecordType = 2
												AND ISNULL(c.LeadRoutingEnabled,'Y') = 'Y'
											FOR XML PATH('')), 1, 1, '')
		END
	
	ELSE
		BEGIN
			SELECT @RoutingAgents = IdRecord
			FROM dbo.AppUser  WITH(NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdRecord = @LatestNotifiedAgent
				AND RecordType = 2
				AND ISNULL(LeadRoutingEnabled,'Y') = 'Y'
		END
	

	-------------------------------------------------------------------------------------------------------------------------
	-- Return Lead Information
	-------------------------------------------------------------------------------------------------------------------------

	IF @IdAccount IS NOT NULL
		BEGIN
			
			SELECT 
				IdLead							= a.IdLead, 
				IdContact						= a.IdContact,
				IdParentContact					= ct.IdParentContact,
				IdWebsite						= a.IdWebsite,
				IdAccount						= ct.IdAccount,
				IdAccountGroup					= ct.IdAccountGroup,
				Name							= ct.Name, 
				Email							= ct.Email, 
				Phone							= ct.Phone, 
				LastActive						=  a.DateLastActive, 
				ContactListingsCount			= dbo.udf_CRM_GetContactListingsCount(a.IdLead),
				SavedListingsCount				= dbo.udf_CRM_SavedEntryCount(a.IdUser, a.IdWebsite, 'Listing', NULL),
				SavedSearchesCount				= dbo.udf_CRM_SavedEntryCount(a.IdUser, a.IdWebsite, 'Search', NULL),		
				DateCreated						= ct.DateCreated, 
				IdUser							= a.IdUser,
				IdAgent							= ct.IdAgent,
				IdLeadStatus					= a.IdLeadStatus,
				LeadStatusName					= s.Name,
				IdLeadType						= a.IdLeadType,
				LeadRoutingVerificationCode		= ISNULL(CASE WHEN @IdAgent IS NULL THEN NULL ELSE p.VerificationCode END, ''),
				SubscribedToEmails				= CASE WHEN (ct.Email = CU.Email AND (CU.IdAgent = ISNULL(@IdAgent,'') OR CU.IdAgent='')) THEN -1 ELSE ct.SubscribedToEmails END,
				LeadFlag						= a.LeadFlag,
				Tag								= STUFF(
													(SELECT ',' + Ct1.Tag
													FROM ContactTag CT1
													WHERE CT1.IdContact = ct.IdContact AND ISNULL(CT1.Active,1)=1
													FOR XML PATH('')),1,1,''),
				RecommendedLeadToken			= ISNULL(r.RecommendedLeadToken, ''),
				LeadRoutingVertificationCode	= @VerificationCode,
				ContactFlag                     = ISNULL(ct.ContactFlag,''),
				ct.Website,
				ct.OfficeLocation,
				ct.Title,
				ct.Budget,
				ct.IdCompany,
				ct.Consultant
			FROM dbo.Lead a  WITH(NOLOCK)
				INNER JOIN dbo.Contact ct  WITH(NOLOCK)
					ON a.IdContact = ct.IdContact
				INNER JOIN dbo.LeadStatus s  WITH(NOLOCK)
					ON a.IdLeadStatus = s.IdLeadStatus
				LEFT JOIN dbo.Process_LeadRouting p  WITH(NOLOCK)
					ON a.IdLead = p.IdLead
				LEFT JOIN dbo.RecommendedLeadTokens r  WITH(NOLOCK)
					ON a.IdLead = r.IdLead
				LEFT JOIN dbo.Configuration_UnsubscribedEmails CU  WITH(NOLOCK)
					ON ct.Email = CU.Email AND CU.IdWebsite=@IdWebsite
			WHERE a.IdLead = @IdLead
				AND a.IdLeadStatus > 0
				AND (ct.IdAccount = @IdAccount OR @IdAccount = 0)
				AND ct.IdAccountGroup = @IdAccountGroup
				AND (ct.IdAgent = ISNULL(@IdAgent, ct.IdAgent)
						OR (a.IdLeadStatus >= 1000 AND a.IdLeadStatus <= 2000) -- IF GTS CUSTOMER
						OR (LEN(@RoutingAgents) > 0 AND ',' + @RoutingAgents + ',' LIKE '%,' + @IdAgent + ',%')
						OR ct.IdAgent IN (Select IdAgent from #Cache_AgentTeamIdAgents))
						

		END

END

GO

GRANT EXEC ON [dbo].[usp_CRM_GetSavedLeadById] TO [crm]