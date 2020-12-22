SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

---exec [usp_Report_AFH_GetAgentLeadDistribution] 10,912,1
CREATE OR ALTER PROCEDURE [dbo].[usp_Report_AFH_GetAgentLeadDistribution]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@IdWebsite INT=NULL,
	@WebsiteName Varchar(200)=NULL,
	@PortfolioName Varchar(200)=NULL
	--@SIRName Varchar(200)=NULL

AS
BEGIN

SELECT	@IdWebsite=IdWebsite,
		@WebsiteName='SUBTOTAL_'+AccountName+' '+WebsiteURL,
		@PortfolioName='SUBTOTAL_My Portfolio Users '+WebsiteURL
		--@SIRName='[SUBTOTAL_SIR Corp www.sothebysrealty.com]'
		FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@IdAccount

SELECT AgentName, COUNT(*) AS CNT 
INTO #T1
FROM 
(SELECT ISNULL(c.AgentNameFirst + ' ' + c.AgentNameLast, '[unassigned]') AS AgentName FROM dbo.Lead a WITH (NOLOCK)
INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
LEFT JOIN dbo.Cache_Agent c WITH (NOLOCK) ON b.IdAgent = c.IdAgent AND c.IdWebsite = @IdWebsite
WHERE b.IdAccount = @IdAccount AND b.IdAccountGroup =@IdAccountGroup AND a.IdWebsite = @IdWebsite) a
GROUP BY AgentName

SELECT AgentName, COUNT(*) AS CNT 
INTO #T2
FROM 
(SELECT ISNULL(c.AgentNameFirst + ' ' + c.AgentNameLast, '[unassigned]') AS AgentName FROM dbo.Lead a WITH (NOLOCK)
INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
LEFT JOIN dbo.Cache_Agent c WITH (NOLOCK) ON b.IdAgent = c.IdAgent AND c.IdWebsite = @IdWebsite
WHERE b.IdAccount = @IdAccount AND b.IdAccountGroup =@IdAccountGroup AND a.IdWebsite = 180) a
GROUP BY AgentName

SELECT AgentName, COUNT(*) AS CNT 
INTO #T3
FROM 
(SELECT ISNULL(c.AgentNameFirst + ' ' + c.AgentNameLast, '[unassigned]') AS AgentName 
FROM dbo.Cache_MyPortfolio a WITH (NOLOCK)
LEFT JOIN dbo.Cache_Agent c WITH (NOLOCK) ON a.IdAgent = c.IdAgent AND c.IdWebsite = @IdWebsite
WHERE a.IdWebsite = @IdWebsite) a
GROUP BY AgentName

SELECT AgentName INTO #T4
FROM 
(SELECT (AgentNameFirst + ' ' + AgentNameLast) AS AgentName, 1 AS DispOrder FROM dbo.Cache_Agent WITH (NOLOCK) WHERE IdWebsite = @IdWebsite
UNION
SELECT '[unassigned]' AS AgentName, 2 AS DispOrder) a
ORDER BY DispOrder, AgentName

SELECT a.AgentName, 
	ISNULL(b.CNT, 0) AS 'Website', 
	ISNULL(c.CNT, 0) AS [SUBTOTAL_SIR Corp www.sothebysrealty.com], 
	ISNULL(d.CNT, 0) AS 'Portfolio',  
	ISNULL(b.CNT, 0) + ISNULL(c.CNT, 0) + ISNULL(d.CNT, 0) AS [SUBTOTAL_Total Leads]
	INTO #T5
FROM #T4 a 
LEFT JOIN #T1 b ON a.AgentName = b.AgentName
LEFT JOIN #T2 c ON a.AgentName = c.AgentName
LEFT JOIN #T3 d ON a.AgentName = d.AgentName


EXEC tempdb..sp_rename '#T5.Website', @WebsiteName, 'column'
EXEC tempdb..sp_rename '#T5.Portfolio', @PortfolioName, 'column'
--EXEC tempdb..sp_rename '#T5.SIR', @SIRName, 'column'


SELECT * FROM #T5 order by AgentName

DROP TABLE #T1,#T2,#T3,#T4,#T5

END
GO

GRANT EXEC ON usp_Report_AFH_GetAgentLeadDistribution
TO CRM
