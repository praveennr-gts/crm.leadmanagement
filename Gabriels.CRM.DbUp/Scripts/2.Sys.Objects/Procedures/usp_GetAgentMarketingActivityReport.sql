SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetAgentMarketingActivityReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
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
		,RegionName VARCHAR(50)
		)
	DECLARE @DERegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		,RegionName
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
		,C.RegionName
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	INNER JOIN Regions C ON B.IdRegion = c.IdRegion
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	INSERT INTO @DERegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	INNER JOIN Regions C ON B.IdRegion = c.IdRegion
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND C.RegionName IN (
			'Brooklyn'
			,'Long Island'
			,'Westchester'
			,'Hamptons'
			)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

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

	SELECT DISTINCT a.*
	INTO #AppUser
	FROM dbo.vw_AppUser_AppUserContexts a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = b.IdAccountGroup
	LEFT JOIN @DERegionAccountHierarchy DAH ON DAH.IdAccountGroup = b.IdAccountGroup
		AND (
			b.AccountHierarchy LIKE DAH.AccountHierarchy + '/%'
			OR b.AccountHierarchy = DAH.AccountHierarchy
			)
	WHERE a.RecordType = 2
		AND a.AccountHierarchy LIKE @AccountHierarchy + '%'
		AND a.Active = 'Y'
		AND a.DefaultContext = 1
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND (
					(
						AH.RegionName IN (
							'NewYork City'
							,'New York State'
							)
						AND (
							b.AccountHierarchy LIKE AH.AccountHierarchy + '/%'
							OR b.AccountHierarchy = AH.AccountHierarchy
							)
						AND DAH.AccountHierarchy IS NULL
						)
					OR (
						AH.RegionName NOT IN (
							'NewYork City'
							,'New York State'
							)
						AND (
							b.AccountHierarchy LIKE AH.AccountHierarchy + '/%'
							OR b.AccountHierarchy = AH.AccountHierarchy
							)
						)
					)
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
	WHERE CONVERT(varchar,b.DateModified,101) >= @StartDate
		AND CONVERT(varchar,b.DateModified,101) <= @EndDate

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
	WHERE CONVERT(varchar,b.DateCreated,101) >= @StartDate
		AND CONVERT(varchar,b.DateCreated,101) <= @EndDate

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
		,Count(*) AS SocialMediaTemplateCount
	INTO #AgentsCreatedSocialMediaTemplate
	FROM #AppUser a
	INNER JOIN Events_Templates b ON a.IdAppUser = b.IdAppUser
	WHERE b.IdEventType = 1
		AND CONVERT(varchar,b.DateCreated,101) >= @StartDate
		AND CONVERT(varchar,b.DateCreated,101) <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS SocialMediaTemplateDownloadCount
	INTO #AgentsDownloadedSocialMediaTemplate
	FROM #AppUser a
	INNER JOIN Events_Templates b ON a.IdAppUser = b.IdAppUser
	WHERE b.IdEventType = 2
		AND CONVERT(varchar,b.DateCreated,101) >= @StartDate
		AND CONVERT(varchar,b.DateCreated,101) <= @EndDate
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
	WHERE CONVERT(varchar,b.DateCreated,101) >= @StartDate
		AND CONVERT(varchar,b.DateCreated,101) <= @EndDate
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

	SELECT ISNULL(EmailTemplatesCreated, 0) AS [# Email Templates Created]
		,ISNULL(EmailSent, 0) AS [# Sent]
		,ISNULL(EmailUnSubscribed, 0) AS [# Unsubscribed]
		,ISNULL(EmailBounced, 0) AS [# Bounced]
		,ISNULL(SocialMediaTemplatesCreated, 0) AS [# Social Media Templates Created]
		,ISNULL(SocialMediaTemplatesDownLoaded, 0) AS [# Social Media Templates Downloaded]
		,ISNULL(PropertyWebsiteTotal, 0) AS [# Property Websites]
		,ISNULL(PropertyWebsiteDomain, 0) AS [# Custom Domains]
	FROM #FinalTable
	ORDER BY IdNo
END

GO

GRANT EXEC
	ON [dbo].usp_GetAgentMarketingActivityReport
	TO [crm]