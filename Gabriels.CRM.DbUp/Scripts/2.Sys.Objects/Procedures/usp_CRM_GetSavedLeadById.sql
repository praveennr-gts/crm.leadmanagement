SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetSavedLeadById]
	@IdLead INT,
	@AuthenticationToken VARCHAR(500) = NULL
AS 
BEGIN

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
		@IdAgent			= CASE WHEN RecordType = 2 THEN IdAgent ELSE NULL END
	FROM dbo.vw_AppUser_AppUserContexts WITH(NOLOCK)
	WHERE AuthenticationToken = @AuthenticationToken
		AND DefaultContext = 1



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
												INNER JOIN dbo.vw_AppUser_AppUserContexts c  WITH(NOLOCK)
													ON a.IdAccountGroup = c.IdAccountGroup AND a.IdAccount = c.IdAccount AND b.IdAgent = c.IdAgent
											WHERE a.IdTeam = @LatestNotifiedAgent
												AND c.RecordType = 2
												AND c.DefaultContext = 1
												AND ISNULL(c.LeadRoutingEnabled,'Y') = 'Y'
											FOR XML PATH('')), 1, 1, '')
		END
	
	ELSE
		BEGIN
			SELECT @RoutingAgents = IdAgent
			FROM dbo.vw_AppUser_AppUserContexts  WITH(NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdAgent = @LatestNotifiedAgent
				AND RecordType = 2
				AND ISNULL(LeadRoutingEnabled,'Y') = 'Y'
				AND DefaultContext = 1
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
				Name							= ISNULL(ct.FirstName,'')+' '+ISNULL(ct.LastName,''), 
				Email							= cee.Email, 
				Phone							= cp.Phone, 
				LastActive						=  a.DateLastActive, 
				ContactListingsCount			= dbo.udf_CRM_GetContactListingsCount(a.IdLead),
				SavedListingsCount				= dbo.udf_CRM_SavedEntryCount(a.IdUser, a.IdWebsite, 'Listing', NULL),
				SavedSearchesCount				= dbo.udf_CRM_SavedEntryCount(a.IdUser, a.IdWebsite, 'Search', NULL),		
				DateCreated						= ct.DateCreated, 
				IdUser							= a.IdUser,
				IdAgent							= ct.IdAgent,
				AgentName						= LTRIM(RTRIM(ca.AgentNameFirst + ' ' + ca.AgentNameLast)),
				IdLeadStatus					= a.IdLeadStatus,
				LeadStatusName					= s.Name,
				IdLeadType						= a.IdLeadType,
				LeadRoutingVerificationCode		= ISNULL(CASE WHEN @IdAgent IS NULL THEN NULL ELSE p.VerificationCode END, ''),
				SubscribedToEmails				= CASE WHEN (cee.Email = CU.Email AND (CU.IdAgent = ISNULL(@IdAgent,'') OR CU.IdAgent='')) THEN 0 ELSE ct.SubscribedToEmails END,
				LeadFlag						= a.LeadFlag,
				Tag								= STUFF(
													(SELECT '^' + Ct1.Tag
													FROM ContactTag CT1
													WHERE CT1.IdContact = ct.IdContact AND ISNULL(CT1.Active,1)=1
													FOR XML PATH('')),1,1,''),
				LeadRoutingVertificationCode	= @VerificationCode,
				ContactFlag                     = ISNULL(ct.ContactFlag,''),
				ct.Website,
				ct.OfficeLocation,
				ct.Title,
				ct.Budget,
				ct.IdCompany,
				ct.Consultant,
				ct.Birthday,
				ct.Anniversary,
				ct.PurchaseDate,
				ct.Notes,
				cc.Name as CompanyName,
				cc.EmployeeCount
			FROM dbo.Lead a  WITH(NOLOCK)
				INNER JOIN dbo.Contact ct  WITH(NOLOCK)
					ON a.IdContact = ct.IdContact
				INNER JOIN dbo.LeadStatus s  WITH(NOLOCK)
					ON a.IdLeadStatus = s.IdLeadStatus
				LEFT JOIN dbo.Process_LeadRouting p  WITH(NOLOCK)
					ON a.IdLead = p.IdLead
				LEFT JOIN dbo.Configuration_UnsubscribedEmails CU  WITH(NOLOCK)
					ON ct.Email = CU.Email AND CU.IdWebsite=@IdWebsite
				LEFT JOIN ContactEmails cee
					ON a.IdContact=cee.Idcontact AND cee.[Primary]=1
				LEFT JOIN ContactPhones cp
					ON a.IdContact=cp.IdContact AND cp.[Primary]=1
				LEFT JOIN ContactCompanies cc
					ON ct.IdCompany=cc.IdCompany
				LEFT JOIN Cache_Agent_ContactInfo ca WITH (NOLOCK)
					ON ct.IdAgent=ca.IdAgent AND ca.IdWebsite = @IdWebsite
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


GRANT EXEC ON [dbo].usp_CRM_GetSavedLeadById TO [crm]