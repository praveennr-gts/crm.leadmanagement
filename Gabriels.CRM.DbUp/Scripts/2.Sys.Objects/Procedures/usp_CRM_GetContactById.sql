
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactById') IS NOT NULL
    DROP PROCEDURE usp_CRM_GetContactById
GO
Create PROCEDURE [dbo].[usp_CRM_GetContactById]--- 947241,'ABC27152-C2FC-49C9-A9B8-7B0F5C84F06C'
	@IdContact INT,
	@AuthenticationToken VARCHAR(500) = NULL,
	@AllowAgentAccessBrokerContacts CHAR(1) = 'N'
AS
BEGIN

	--08/21/15: Adjust DateCreated with UTC offset for display


	------------------------------------------------------------------
	-- Temporary Variables
	------------------------------------------------------------------

	DECLARE @IdAccount INT,
			@IdAccountGroup INT,
			@IdAgent VARCHAR(50),
			@IdWebsite INT


	------------------------------------------------------------------
	-- User Details
	------------------------------------------------------------------

	SELECT
		@IdAccount		= IdAccount,
		@IdAccountGroup	= IdAccountGroup,
		@IdAgent		= CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END
	FROM dbo.AppUser WITH(NOLOCK)
	WHERE AuthenticationToken = @AuthenticationToken

	SELECT @IdWebsite=IdWebsite FROM dbo.Cache_ParentAccounts WITH(NOLOCK) WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@IdAccount
	

	IF @AllowAgentAccessBrokerContacts = 'Y'
		BEGIN
			SET @IdAgent = NULL
		END

	SELECT IdAgent INTO #Cache_AgentTeamIdAgents
	FROM dbo.TeamAgentAssociation WITH(NOLOCK)
	WHERE IdTeam IN (
		SELECT a.IdTeam FROM dbo.TeamAgentAssociation a WITH(NOLOCK)
		INNER JOIN dbo.Team b WITH(NOLOCK) ON a.IdTeam = b.IdTeam
		WHERE a.IdAgent = @IdAgent AND a.IsTeamLeader = 'Y' 
		AND b.IdAccountGroup = @IdAccountGroup --Assume IdAgent is unique for same IdAccountGroup
	)

	SET	@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount) 


	------------------------------------------------------------------
	-- User Details
	------------------------------------------------------------------


				
	IF @IdAccount IS NOT NULL
		BEGIN
			SELECT
				IdContact				= a.IdContact,	
				IdContactGroup			= a.IdContactGroup,	
				ContactGroupName		= b.Name,
				IdParentContact			= a.IdParentContact,
				ParentContactName		= ISNULL(c.Name, ''),
				IdAccount				= a.IdAccount,
				IdAccountGroup			= a.IdAccountGroup,
				IdAgent					= a.IdAgent,
				Name					= a.Name,
				Email					= cee.Email,
				Emails					= ce1.Email,
				Phone					= cp.Phone,
				Phones					= ce1.Phone,
				ExtraInfo				= a.ExtraInfo,
				Tag						= ce1.tag,
				DateCreated				= dbo.udf_CRM_GetUTCAdjustedDateTime(a.IdAccountGroup, a.IdAccount, a.DateCreated, NULL),
				Active					= a.Active,
				IdLead					= COALESCE(d.IdLead, e.IdLead, -1),
				IdLeadStatus			= d.IdLeadStatus,
				SubscribedToEmails		= CASE WHEN (cee.Email = CU.Email AND (CU.IdAgent = ISNULL(@IdAgent,'') OR CU.IdAgent='')) THEN -1 ELSE a.SubscribedToEmails END,
				a.Title,
				a.Birthday,
				a.Anniversary,
				cpt.IdPurchaseType,
				cpt.Name as PurchaseName,
				cc.IdCompany,
				cc.Name as CompanyName,
				cc.EmployeeCount,
				a.PurchaseDate,
				Address1				= ca.Address1,
				Address2				= ca.Address2,
				City					= ca.City,
				State					= ca.State,
				Zip						= ca.Zip,
				Country					= ca.Country,
				a.Consultant,
				a.Budget,
				a.Notes,
				a.Website,
				a.OfficeLocation


				
			FROM dbo.Contact a WITH(NOLOCK)
				INNER JOIN dbo.ContactGroup b WITH(NOLOCK)
					ON a.IdContactGroup = b.IdContactGroup
				LEFT JOIN dbo.Contact c WITH(NOLOCK)
					ON a.IdParentContact = c.IdContact
				LEFT JOIN dbo.Lead d WITH(NOLOCK)
					ON a.IdContact = d.IdContact AND d.IdLeadStatus > 0
				LEFT JOIN dbo.Lead e WITH(NOLOCK)
					ON c.IdContact = e.IdContact AND e.IdLeadStatus > 0
				left Join ContactPurchaseType cpt
					ON a.IdPurchaseType=cpt.IdPurchaseType
				left Join ContactCompanies cc
					ON a.IdCompany=cc.IdCompany
				LEFT JOIN ContactEmails cee
					ON a.IdContact=cee.Idcontact AND cee.[Primary]=1
				Inner Join [vw_ContactDetails] ce1
					ON a.IdContact=ce1.IdContact
				LEFT JOIN ContactPhones cp
					ON a.IdContact=cp.IdContact AND cp.[Primary]=1
				LEFT JOIN (select Idcontact,Address1,Address2,City,State,Zip,Country,
						ROW_NUMBER() OVER(PARTITION BY IdContactAddress ORDER BY IdContactAddress) as RowNo 
						from ContactAddresses) ca
					ON a.IdContact=ca.IdContact  AND RowNo=1
				LEFT JOIN dbo.Configuration_UnsubscribedEmails CU WITH(NOLOCK)
					ON cee.Email = CU.Email AND CU.IdWebsite=@IdWebsite
			WHERE a.IdContact = @IdContact
				AND (a.IdAccount = @IdAccount OR @IdAccount = 0)
				AND a.IdAccountGroup = @IdAccountGroup
				AND (a.IdAgent = ISNULL(@IdAgent, a.IdAgent) 
					OR d.IdLeadStatus >= 1000 
					OR e.IdLeadStatus >= 1000
					OR a.IdAgent IN (Select IdAgent from #Cache_AgentTeamIdAgents)
					OR b.IsShared = 'Y')
				AND a.Active = 1
		END

END


GO

GRANT EXEC ON [dbo].usp_CRM_GetContactById TO [crm]