SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetSavedLeads') IS NOT NULL
    DROP PROCEDURE usp_CRM_GetSavedLeads
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetSavedLeads]
	@IdAccountGroup INT, -- IdAgent is uniquely identified under each IdAccountGroup
	@IdAgent nvarchar(50) = NULL,
	@IdAccount INT = NULL,	
	@Mode INT = 1,
	-- 0 - Basic Mode, Returns only idLead, Name, Email. Honor IdLeads filter. -- adding IdLeadType
	-- 1 - Advanced Mode, Returns all data, including all different counts.	
	-- 2 - Advanced Mode, Returns all data for customers, no counts
	@IdLeads VARCHAR(MAX) = NULL,
	@AllowBrokerAccessAgentLeads CHAR(1)='Y'	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @IdWebsite_Status INT = 0 

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)

	SELECT @IdWebsite_Status = IdWebsite FROM Cache_ParentAccounts WITH(NOLOCK) WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount

	IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_ContactStatus WHERE IdWebsite = @IdWebsite_Status)
	SET @IdWebsite_Status = 0

	
	Select ce1.* INTO #ContactDetails
	FROM dbo.[vw_ContactDetails] ce1
	Inner Join Contact a1
	ON ce1.IdContact=a1.Idcontact
	Where a1.IdAccountGroup=@IdAccountGroup
	AND ( a1.IdAccount=@IdAccount OR @IdAccount=0)


	--08/21/15: Adjust LastActive with UTC offset for display

	IF @IdAccountGroup = 530 AND @IdAccount = 1
		BEGIN
			SET @AllowBrokerAccessAgentLeads = 'N'
		END

	SELECT IdAgent INTO #Cache_AgentTeamIdAgents
	FROM dbo.TeamAgentAssociation  WITH(NOLOCK)
	WHERE IdTeam IN (
		SELECT a.IdTeam FROM dbo.TeamAgentAssociation a  WITH(NOLOCK)
		INNER JOIN dbo.Team  b  WITH(NOLOCK) ON a.IdTeam = b.IdTeam
		WHERE a.IdAgent = @IdAgent AND a.IsTeamLeader = 'Y' 
		AND b.IdAccountGroup = @IdAccountGroup --Assume IdAgent is unique for same IdAccountGroup
	)
	
	IF @Mode = 1
		BEGIN
			SELECT 
				IdAgent					= ct.IdAgent, 
				IdWebsite				= a.IdWebsite,
				IdLead					= a.IdLead, 
				IdContact				= ct.IdContact,
				IdAccount				= ct.IdAccount,
				IdAccountGroup			= ct.IdAccountGroup,
				Name					= ISNULL(ct.FirstName,'')+' '+ISNULL(ct.LastName,''), 
				Email					= cee.Email, 
				Emails					= cvw.Email,
				Phone					= cp.Phone,
				Phones					= cvw.Phone,
				Tag						= cvw.Tag,
				IdUser					= a.IdUser,
				--LastActive			= dbo.udf_CRM_GetUTCAdjustedDateTime(ct.IdAccountGroup, ct.IdAccount, a.DateLastActive, NULL),
				LastActive				= a.DateLastActive,
				ContactListingsCount	= ISNULL(d.ContactListingsCount, 0), --dbo.udf_CRM_GetContactListingsCount(a.IdLead),
				SavedListingsCount		= ISNULL(d.SavedListingsCount, 0), --dbo.udf_CRM_SavedEntryCount(a.IdUser, a.IdWebsite, 'Listing', @IdAgent),
				SavedSearchesCount		= ISNULL(d.SavedSearchesCount, 0), --dbo.udf_CRM_SavedEntryCount(a.IdUser, a.IdWebsite, 'Search', @IdAgent),
				ListingSearchesCount	= ISNULL(d.ListingSearchesCount, 0), --dbo.udf_CRM_GetListingSearchCount(a.IdLead),
				IdContactStatus			= ct.IdContactStatus,
				ContactStatusName			= s.Name,
				IdLeadType				= a.IdLeadType,
				SubscribedToEmails		= ct.SubscribedToEmails,
				LeadFlag				= a.LeadFlag,
				ExtraInfo				= ct.ExtraInfo
			FROM Lead a
				INNER JOIN dbo.Contact ct
					ON a.IdContact = ct.IdContact
				INNER JOIN dbo.Configuration_ContactStatus s
					ON ct.IdContactStatus = s.IdContactStatus AND s.IdWebsite = @IdWebsite_Status
				LEFT JOIN dbo.Cache_ClientListingPortfolioCount d
					ON a.IdLead = d.IdLead
				LEFT JOIN ContactEmails cee
					ON a.IdContact=cee.Idcontact AND cee.[Primary]=1
				LEFT JOIN ContactPhones cp
					ON a.IdContact=cp.IdContact AND cp.[Primary]=1
				LEFT JOIN #ContactDetails cvw
					ON ct.IdContact=cvw.Idcontact
			WHERE (
				ct.IdAgent=ISNULL(@IdAgent, CASE WHEN @AllowBrokerAccessAgentLeads='Y' THEN ct.IdAgent ELSE '' END)
				OR (a.LeadFlag='Company Lead' AND @IdAgent IS NULL AND @IdAccountGroup=530)
				OR ct.IdAgent IN (SELECT IdAgent FROM #Cache_AgentTeamIdAgents)
				)
				AND (ct.IdAccount = @IdAccount OR @IdAccount = 0 )
				AND ct.IdAccountGroup = @IdAccountGroup
				AND ct.IdContactStatus > 0
				AND ct.IdContactStatus < 1000
				AND ct.Active = 1

				AND 1=CASE WHEN ct.IdAccount<>874 THEN 1
				 WHEN ct.IdAccountGroup=10 AND ct.IdAccount=874 AND ISNULL(@IdAgent,'')='' AND ISNULL(a.LeadFlag,'')<>'Company Lead' THEN 0
							ELSE 1 END
			ORDER BY Name ASC		
		END
	
	IF @Mode = 2
		BEGIN
			SELECT 
				IdAgent				= ct.IdAgent, 
				IdWebsite			= a.IdWebsite,
				IdLead				= a.IdLead, 
				IdContact			= ct.IdContact,
				IdAccount			= ct.IdAccount,
				IdAccountGroup		= ct.IdAccountGroup,
				Name				= ISNULL(ct.FirstName,'')+' '+ISNULL(ct.LastName,''), 
				Email					= cee.Email, 
				Emails					= cvw.Email,
				Phone					= cp.Phone,
				Phones					= cvw.Phone,
				Tag						= cvw.Tag,
				IdUser				= a.IdUser,
				--LastActive		= dbo.udf_CRM_GetUTCAdjustedDateTime(ct.IdAccountGroup, ct.IdAccount, a.DateLastActive, NULL),
				LastActive			= a.DateLastActive,
				IdContactStatus		= ct.IdContactStatus,
				ContactStatusName		= s.Name,
				IdLeadType			= a.IdLeadType,
				SubscribedToEmails	= ct.SubscribedToEmails,
				LeadFlag			= a.LeadFlag
			FROM Lead a 	
				INNER JOIN dbo.Contact ct
					ON a.IdContact = ct.IdContact
				INNER JOIN dbo.Configuration_ContactStatus s
					ON ct.IdContactStatus = s.IdContactStatus AND s.IdWebsite = @IdWebsite_Status
				LEFT JOIN ContactEmails cee
					ON a.IdContact=cee.Idcontact AND cee.[Primary]=1
				LEFT JOIN ContactPhones cp
					ON a.IdContact=cp.IdContact AND cp.[Primary]=1
				LEFT JOIN #ContactDetails cvw
					ON ct.IdContact=cvw.Idcontact
			WHERE ct.IdAccount = @IdAccount
				AND ct.IdAccountGroup = @IdAccountGroup 
				AND (ct.IdContactStatus >= 1000 AND ct.IdContactStatus <= 2000)
				AND ct.Active = 1
			ORDER BY Name ASC			
		END
		
	IF @Mode = 0
		BEGIN
			IF @IdLeads IS NULL
				BEGIN	
					SELECT
						IdLead				= a.IdLead, 
						IdContact			= ct.IdContact,
						Name				= ISNULL(ct.FirstName,'')+' '+ISNULL(ct.LastName,''), 
						Email				= cee.Email,
						IdContactStatus		= ct.IdContactStatus,
						IdLeadType			= a.IdLeadType,
						SubscribedToEmails	= ct.SubscribedToEmails,
						IdAgent				= ISNULL(ct.IdAgent,'')
					FROM Lead a 
						INNER JOIN dbo.Contact ct
							ON a.IdContact = ct.IdContact
						LEFT JOIN ContactEmails cee
							ON a.IdContact=cee.Idcontact AND cee.[Primary]=1

					WHERE (
						ct.IdAgent=ISNULL(@IdAgent,CASE WHEN @AllowBrokerAccessAgentLeads='Y' THEN ct.IdAgent ELSE '' END)
						OR (a.LeadFlag='Company Lead' AND @IdAgent IS NULL AND @IdAccountGroup=530)
						OR ct.IdAgent IN (SELECT IdAgent FROM #Cache_AgentTeamIdAgents)
						)
						AND (ct.IdAccount = @IdAccount OR @IdAccount = 0)
						AND ct.IdAccountGroup = @IdAccountGroup
						AND ct.IdContactStatus > 0
						AND ct.Active = 1
					ORDER BY Name ASC
				END
			ELSE
				BEGIN
					SELECT
						IdLead				= a.IdLead, 
						IdContact			= ct.IdContact,
						Name				= ISNULL(ct.FirstName,'')+' '+ISNULL(ct.LastName,''), 
						Email				= cee.Email,
						IdContactStatus		= ct.IdContactStatus,
						IdLeadType			= a.IdLeadType,
						SubscribedToEmails	= ct.SubscribedToEmails,
						IdAgent				= ISNULL(ct.IdAgent,'')
					FROM Lead a
						INNER JOIN dbo.Contact ct
							ON a.IdContact = ct.IdContact
						LEFT JOIN ContactEmails cee
							ON a.IdContact=cee.Idcontact AND cee.[Primary]=1
					WHERE (
						ct.IdAgent=ISNULL(@IdAgent,CASE WHEN @AllowBrokerAccessAgentLeads='Y' THEN ct.IdAgent ELSE '' END)
						OR (a.LeadFlag='Company Lead' AND @IdAgent IS NULL AND @IdAccountGroup=530)
						OR ct.IdAgent IN (SELECT IdAgent FROM #Cache_AgentTeamIdAgents)
						)
						AND (ct.IdAccount = @IdAccount OR @IdAccount = 0)
						AND ct.IdAccountGroup = @IdAccountGroup
						AND a.IdLead IN (SELECT Value FROM dbo.Split(@IdLeads,',')) AND ct.IdContactStatus > 0
						AND ct.Active = 1
				END	
		END



	--IF (@IdAccountGroup IS NOT NULL
	--		AND @IdAccount IS NOT NULL)
	--	BEGIN
	--		DECLARE @Signature VARCHAR(500) = NEWID()

	--		--Update Signature
	--		EXEC usp_Utility_UpdateCacheSignature
	--				@IdAccountGroup = @IdAccountGroup,
	--				@IdAccount = @IdAccount,
	--				@IdAgent = @IdAgent,
	--				@IdCacheType = 100,			--Lead Type
	--				@Signature = @Signature
			
	--		SELECT @Signature AS [Signature]
	--	END


END


GO

GRANT EXEC ON [dbo].usp_CRM_GetSavedLeads TO [crm]
