SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRecommendedLeadContext') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRecommendedLeadContext
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetRecommendedLeadContext]
	@RecommendedLeadToken VARCHAR(500)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON


	--------------------------------------------------------------
	-- Get Context
	--------------------------------------------------------------
	
	SELECT DISTINCT
		IdAccountGroup			= c.IdAccountGroup,
		IdAccount				= c.IdAccount,
		IdLead					= b.IdLead,
		Name					= ISNULL(c.Firstname,'')+' '+ISNULL(c.LastName,''),
		Phone					= cp.Phone,
		Email					= ce.Email,
		IdAgent					= c.IdAgent,
		AgentName				= LTRIM(RTRIM(ISNULL(e.AgentNameFirst,'') + ' ' + ISNULL(e.AgentNameLast,''))),
		AgentPhone				= e.AgentPhonePrimary,
		AgentEmail				= e.AgentEmail,
		AgentPhoto				= e.AgentPhoto,
		BrokerName				= f.AccountName,
		BrokerAddress			= STUFF((ISNULL(', ' + NULLIF(LTRIM(RTRIM(g.AccountAddress1)),''),'')
										+ ISNULL(', ' + NULLIF(LTRIM(RTRIM(g.AccountAddress2)),''),'')
										+ ISNULL(', ' + NULLIF(LTRIM(RTRIM(g.AccountAddressCity)),''),'')
										+ ISNULL(', ' + NULLIF(LTRIM(RTRIM(g.AccountAddressState)),''),'')
										+ ISNULL(', ' + NULLIF(LTRIM(RTRIM(g.AccountAddressZip)),''),'')), 1, 2, ''),
		BrokerLogo				= h.TemplateHeaderLogo,
		IdWebsite				= e.IdWebsite,
		WebsiteURL				= d.WebsiteURL
	FROM dbo.RecommendedLeadTokens a
		INNER JOIN dbo.Lead b
			ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c
			ON b.IdContact = c.IdContact
		LEFT JOIN ContactEmails ce
			ON c.IdContact=ce.IdContact and ce.[Primary] =1
		LEFT JOIN ContactPhones cp
			ON c.IdContact=cp.IdContact and cp.[Primary]=1
		INNER JOIN dbo.Cache_ParentAccounts d
			ON c.IdAccountGroup = d.IdAccountGroup AND c.IdAccount = d.IdAccount
		LEFT JOIN dbo.Cache_Agent e
			ON d.IdWebsite = e.IdWebsite AND c.IdAgent = e.IdAgent
		LEFT JOIN dbo.vw_Admin_Accounts f
			ON c.IdAccountGroup = f.IdAccountGroup AND c.IdAccount = f.IdAccount
		LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] g
			ON f.IdAccountGroup = g.IdAccountGroup AND f.IdAccount = g.IdAccount
		LEFT JOIN dbo.Configuration_Feature h
			ON c.IdAccount = h.IdAccount AND c.IdAccountGroup = h.IdAccountGroup
	WHERE a.RecommendedLeadToken = @RecommendedLeadToken


	SET NOCOUNT OFF

END


	GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRecommendedLeadContext
	TO [crm]
