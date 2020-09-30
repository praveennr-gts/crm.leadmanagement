SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_RefreshCRMUserAccounts') IS NOT NULL
BEGIN
	DROP PROCEDURE [dbo].[usp_Cache_RefreshCRMUserAccounts]
END
GO

CREATE PROCEDURE [dbo].[usp_Cache_RefreshCRMUserAccounts]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT b.IdWebsite
		,c.WebsiteName
		,Count(*) AS TotalUser
		,SUM(CASE 
				WHEN a.RecordType > 2
					THEN 1
				ELSE 0
				END) AS AdminAccount
		,SUM(CASE 
				WHEN a.RecordType = 2
					THEN 1
				ELSE 0
				END) AS AgentAccount
		,e.DateCreated AS LaunchDate
	INTO #Temp
	FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
	INNER JOIN vw_Admin_Website c WITH (NOLOCK) ON b.IdWebsite = c.IdWebSite
	INNER JOIN [CRM_GTS].dbo.GTS_CustomerInfo d ON b.IdWebsite = d.IdWebsite
	INNER JOIN [CRM_GTS].dbo.GTS_CustomerLaunch e ON d.IdLead = e.IdLead
	WHERE a.Active = 'Y'
		AND IdLaunchStatus = 1200
		AND a.DefaultContext = 1
	GROUP BY b.IdWebsite
		,c.WebsiteName
		,e.DateCreated
	ORDER BY c.WebsiteName

	INSERT INTO XcelerateUserAccount (
		DateOfMonth
		,IdWebsite
		,WebsiteName
		,TotalUser
		,AdminAccount
		,AgentAccount
		,LaunchDate
		)
	SELECT CONVERT(VARCHAR(10), getdate(), 101)
		,IdWebsite
		,WebsiteName
		,TotalUser
		,AdminAccount
		,AgentAccount
		,LaunchDate
	FROM #Temp
END
GO

GRANT EXEC
	ON [dbo].usp_Cache_RefreshCRMUserAccounts
	TO [crm]