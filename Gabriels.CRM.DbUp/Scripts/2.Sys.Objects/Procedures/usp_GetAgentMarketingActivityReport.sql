SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetAgentMarketingActivityReport') IS NOT NULL
	DROP PROCEDURE usp_GetAgentMarketingActivityReport
GO

CREATE PROCEDURE [dbo].[usp_GetAgentMarketingActivityReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAgent NVARCharTVP READONLY
	,@IdRegion INT = NULL
	,@IdOffice VARCHAR(20) = NULL
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup1 INT = NULL
		,@IdAccount1 INT = NULL
	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts 
	WHERE IdAppUser = @IdUser AND IsActive = 1

	CREATE TABLE #AccountValues (
		IdNo INT IDENTITY(1, 1)
		,Value VARCHAR(50)
		)

	INSERT INTO #AccountValues (Value)
	SELECT Value
	FROM dbo.Split(@IdOffice, '^')

	SELECT @IdAccountGroup1 = Value
	FROM #AccountValues
	WHERE IdNo = 1

	SELECT @IdAccount1 = Value
	FROM #AccountValues
	WHERE IdNo = 2

	SELECT a.*
	INTO #AppUser
	FROM dbo.vw_AppUser_AppUserContexts a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = b.IdAccountGroup
	WHERE a.RecordType = 2
		AND a.AccountHierarchy LIKE @AccountHierarchy + '%'
		AND a.Active = 'Y' AND a.DefaultContext = 1
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND b.AccountHierarchy LIKE AH.AccountHierarchy + '%'
				)
			)
		AND a.IdAccount = ISNULL(@IdAccount1, a.IdAccount)
		AND (
			a.IdAgent IN (
				SELECT Value
				FROM @IdAgent
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdAgent
				)
			)

	SELECT a.Email
		,a.IdAppUser
		,b.IdEmailTemplate
	INTO #AgentsCreatedTemplates
	FROM #AppUser a
	INNER JOIN EmailTemplate b ON a.IdAppUser = b.IdAppUser
		OR a.IdAgent = b.CreatedBy
	WHERE b.DateModified >= @StartDate
		AND b.DateModified <= @EndDate

	SELECT Email
		,IdAppUser
		,Count(*) AS TemplateCount
	INTO #AgentsCreatedTemplatesCount
	FROM #AgentsCreatedTemplates
	GROUP BY Email
		,IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,b.IdDripEmail
	INTO #AgentEmailSent
	FROM #AgentsCreatedTemplates a
	INNER JOIN Queue_DripEmail b ON a.IdEmailTemplate = b.IdEmailTemplate
	INNER JOIN AppUser c ON c.IdAppUser = a.IdAppUser
		AND b.AuthenticationToken = c.AuthenticationToken
	WHERE b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate

	SELECT a.Email
		,a.IdAppUser
		,count(*) AS EmailSentCount
	INTO #AgentEmailSentCount
	FROM #AgentEmailSent a
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,count(*) AS EmailBouncedCount
	INTO #AgentEmailBounced
	FROM #AgentEmailSent a
	INNER JOIN CampaignEmail b ON a.IdDripEmail = b.IdDripEmail
	WHERE b.ValidationStatus = - 100
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,count(*) AS EmailUnsubscribedCount
	INTO #AgentEmailUnsubscribed
	FROM #AgentEmailSent a
	INNER JOIN CampaignEmail b ON a.IdDripEmail = b.IdDripEmail
	WHERE b.ValidationStatus = - 1
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,count(*) AS PrintTemplateCount
	INTO #AgentsCreatedPrintTemplates
	FROM #AppUser a
	INNER JOIN PrintDocuments b ON a.IdAppUser = b.IdAppUser
	WHERE b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS PrintTemplateDownLoadCount
	INTO #AgentsDownloadedPrintTemplates
	FROM #AppUser a
	INNER JOIN Events_Templates b ON a.IdAppUser = b.IdAppUser
	WHERE b.IdEventType = 3
		AND b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS SocialMediaTemplateCount
	INTO #AgentsCreatedSocialMediaTemplate
	FROM #AppUser a
	INNER JOIN Events_Templates b ON a.IdAppUser = b.IdAppUser
	WHERE b.IdEventType = 1
		AND b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS SocialMediaTemplateDownloadCount
	INTO #AgentsDownloadedSocialMediaTemplate
	FROM #AppUser a
	INNER JOIN Events_Templates b ON a.IdAppUser = b.IdAppUser
	WHERE b.IdEventType = 2
		AND b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
		AND b.DateCreated <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	SELECT DISTINCT a.Email
		,a.IdAppUser
		,c.IdPropertyWebsite
		,c.DedicatedDomain
	INTO #AgentsPropertyWebsite
	FROM #AppUser a
	INNER JOIN PropertyWebsiteRequest b ON a.IdAppUser = b.IdAppUser
	INNER JOIN Listing_PropertyWebsite c ON b.IdPropertyWebsite = c.IdPropertyWebsite
	WHERE b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
		AND b.ProcessStatus = 1

	SELECT Email
		,IdAppUser
		,Count(*) AS PropertyWebsiteCount
	INTO #AgentsPropertyWebsiteCount
	FROM #AgentsPropertyWebsite
	GROUP BY Email
		,IdAppUser

	SELECT Email
		,IdAppUser
		,Count(*) AS PropertyWebsiteDomainCount
	INTO #AgentsPropertyWebsiteDomainCount
	FROM #AgentsPropertyWebsite
	WHERE isnull(DedicatedDomain, '') <> ''
	GROUP BY Email
		,IdAppUser

	CREATE TABLE #FinalTable (
		IdNo INT Identity(1, 1)
		,IdAppUser INT
		,AgentName VARCHAR(50)
		,EmailTemplatesCreated INT
		,EmailSent INT
		,EmailUnSubscribed INT
		,EmailBounced INT
		,PrintTemplatesCreated INT
		,PrintTemplatesDownloaded INT
		,SocialMediaTemplatesCreated INT
		,SocialMediaTemplatesDownLoaded INT
		,PropertyWebsiteTotal INT
		,PropertyWebsiteDomain INT
		)

	INSERT INTO #FinalTable
	VALUES (
		0
		,(
			SELECT Count(*)
			FROM #AppUser
			)
		,(
			SELECT sum(TemplateCount)
			FROM #AgentsCreatedTemplatesCount
			)
		,(
			SELECT sum(EmailSentCount)
			FROM #AgentEmailSentCount
			)
		,(
			SELECT sum(EmailUnsubscribedCount)
			FROM #AgentEmailUnsubscribed
			)
		,(
			SELECT sum(EmailBouncedCount)
			FROM #AgentEmailBounced
			)
		,(
			SELECT sum(PrintTemplateCount)
			FROM #AgentsCreatedPrintTemplates
			)
		,(
			SELECT sum(PrintTemplateDownLoadCount)
			FROM #AgentsDownloadedPrintTemplates
			)
		,(
			SELECT sum(SocialMediaTemplateCount)
			FROM #AgentsCreatedSocialMediaTemplate
			)
		,(
			SELECT sum(SocialMediaTemplateDownloadCount)
			FROM #AgentsDownloadedSocialMediaTemplate
			)
		,(
			SELECT sum(PropertyWebsiteCount)
			FROM #AgentsPropertyWebsiteCount
			)
		,(
			SELECT sum(PropertyWebsiteDomainCount)
			FROM #AgentsPropertyWebsiteDomainCount
			)
		)

	INSERT INTO #FinalTable (
		IdAppUser
		,AgentName
		)
	SELECT IdAppUser
		,FirstName + ' ' + LastName
	FROM #AppUser
	ORDER BY FirstName + ' ' + LastName

	UPDATE a
	SET a.EmailTemplatesCreated = b.TemplateCount
	FROM #FinalTable a
	INNER JOIN #AgentsCreatedTemplatesCount b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.EmailSent = b.EmailSentCount
	FROM #FinalTable a
	INNER JOIN #AgentEmailSentCount b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.EmailUnSubscribed = b.EmailUnsubscribedCount
	FROM #FinalTable a
	INNER JOIN #AgentEmailUnsubscribed b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.EmailBounced = b.EmailBouncedCount
	FROM #FinalTable a
	INNER JOIN #AgentEmailBounced b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.PrintTemplatesCreated = b.PrintTemplateCount
	FROM #FinalTable a
	INNER JOIN #AgentsCreatedPrintTemplates b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.PrintTemplatesDownloaded = b.PrintTemplateDownLoadCount
	FROM #FinalTable a
	INNER JOIN #AgentsDownloadedPrintTemplates b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.SocialMediaTemplatesCreated = b.SocialMediaTemplateCount
	FROM #FinalTable a
	INNER JOIN #AgentsCreatedSocialMediaTemplate b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.SocialMediaTemplatesDownLoaded = b.SocialMediaTemplateDownloadCount
	FROM #FinalTable a
	INNER JOIN #AgentsDownloadedSocialMediaTemplate b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.PropertyWebsiteTotal = b.PropertyWebsiteCount
	FROM #FinalTable a
	INNER JOIN #AgentsPropertyWebsiteCount b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.PropertyWebsiteDomain = b.PropertyWebsiteDomainCount
	FROM #FinalTable a
	INNER JOIN #AgentsPropertyWebsiteDomainCount b ON a.IdAppUser = b.IdAppUser

	SELECT AgentName AS [Total Users/AgentName]
		,EmailTemplatesCreated AS [Email Templates # Created]
		,EmailSent AS [# Sent]
		,EmailUnSubscribed AS [# Unsubscribed]
		,EmailBounced AS [# Bounced]
		,PrintTemplatesCreated AS [Print Templates # Created]
		,PrintTemplatesDownloaded AS [Print Templates # Downloaded]
		,SocialMediaTemplatesCreated AS [Social Media Templates # Created]
		,SocialMediaTemplatesDownLoaded AS [Social Media Templates # Downloaded]
		,PropertyWebsiteTotal AS [Property Websites # Total]
		,PropertyWebsiteDomain AS [# Custom Domain]
	FROM #FinalTable
	ORDER BY IdNo
END

GO

GRANT EXEC
	ON [dbo].usp_GetAgentMarketingActivityReport
	TO [crm]