SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetMonthlyBillingReportSummary] --434,435,0,'01/1/2020','12/31/2020'
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	SET @EndDate = DATEADD(dd, 1, @EndDate)

	SELECT c.idwebsite
		,ISNULL(b.FirstName + ' ' + b.LastName, d.websitename) AS name
		,a.LeadFlag
		,a.idlead
	INTO #AllClient
	FROM lead a WITH(NOLOCK)
	INNER JOIN Contact b WITH(NOLOCK) ON a.idcontact = b.idcontact
	LEFT JOIN GTS_CustomerInfo c WITH(NOLOCK) ON a.idlead = c.idlead
	LEFT JOIN vw_Admin_Website d WITH(NOLOCK) ON c.idwebsite = d.idwebsite
	WHERE IdContactStatus IN (
			1000
			,1200
			,1700
			)
		AND (
			a.LeadFlag LIKE '%affinity%'
			OR a.LeadFlag LIKE '%xcelerate%'
			)
		AND b.active = 1

	---and c.idwebsite not in(577,352,318,521) or C.IdWebsite IN(432,271,504,272,489,576,288,395,398)
	SELECT a.idlead
		,b.DateCreated AS 'Affinity Launch Date'
		,c.DateCreated AS 'Xcelerate Launch Date'
	INTO #AllClientLaunchStatus
	FROM #AllClient a
	LEFT JOIN GTS_CustomerLaunch b ON a.idlead = b.idlead
		AND b.IdLaunchStatus = 1000
	LEFT JOIN GTS_CustomerLaunch c ON a.idlead = c.idlead
		AND c.IdLaunchStatus = 1200

	SELECT CASE 
			WHEN B.CorpIdWebsite IS NOT NULL AND B.CorpIdWebsite = 170 
				THEN B.RegionIdWebsite
			WHEN B.CorpIdWebsite IS NOT NULL AND B.CorpIdWebsite <> 170
				THEN B.CorpIdWebsite
			ELSE A.Idwebsite
			END IdWebsite
		,count(*) AS 'AgentCount'
	INTO #AgentCount
	FROM CRM_Listings.dbo.History_Agents_Data A
	LEFT JOIN CRM.dbo.Configuration_CorpRegionWebsiteMapping B ON A.Idwebsite = B.RegionIdWebsite
	WHERE convert(DATE, dateadd(mm, 1, dateadd(dd, - DAY(@StartDate) + 1, @StartDate)), 101) = convert(DATE, DateTimeProcessed)
	GROUP BY CASE 
			WHEN B.CorpIdWebsite IS NOT NULL AND B.CorpIdWebsite = 170 
				THEN B.RegionIdWebsite
			WHEN B.CorpIdWebsite IS NOT NULL AND B.CorpIdWebsite <> 170
				THEN B.CorpIdWebsite
			ELSE A.Idwebsite
			END

	SELECT CASE 
			WHEN B.CorpIdWebsite IS NOT NULL AND B.CorpIdWebsite = 170 
				THEN B.RegionIdWebsite
			WHEN B.CorpIdWebsite IS NOT NULL AND B.CorpIdWebsite <> 170
				THEN B.CorpIdWebsite
			ELSE A.Idwebsite
			END IdWebsite
		,count(*) AS 'PAWCount'
	INTO #PAWCount
	FROM dbo.GTS_Billing_PAW A
	LEFT JOIN CRM.dbo.Configuration_CorpRegionWebsiteMapping B ON A.Idwebsite = B.RegionIdWebsite
	WHERE convert(DATE, SnapShotDate) = CAST(LEFT(DATEADD(m, 1, @StartDate - DAY(@StartDate) + 1), 11) AS DATE)
	GROUP BY CASE 
			WHEN B.CorpIdWebsite IS NOT NULL AND B.CorpIdWebsite = 170 
				THEN B.RegionIdWebsite
			WHEN B.CorpIdWebsite IS NOT NULL AND B.CorpIdWebsite <> 170
				THEN B.CorpIdWebsite
			ELSE A.Idwebsite
			END

	SELECT Idwebsite
		,TotalUser
	INTO #ActiveCRMUsers
	FROM [XcelerateClient_UserAccount_SnapShot_ReportSummary]
	WHERE convert(DATE, dateofmonth) = convert(DATE, @StartDate)

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	----GET THE PROPERTY WEBSITE DETAILS
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------		
	CREATE TABLE #TEMP (
		Id INT Identity
		,IdWebsite INT
		,[Client Name] VARCHAR(500)
		,[# of Property Website Created] INT
		,[# of Dedicated Domain Purchased] NVARCHAR(500)
		)

	SELECT LEFT(IdListing, 3) IdWebsite
		,InitialDedicatedDomain
		,DateCreated
		,DateAddedInitialDedicatedDomain
		,RenewedDate
		,WebsiteUrl
		,DedicatedDomain
	INTO #Listing_PropertyWebsite
	FROM [CRM].[dbo].Listing_PropertyWebsite
	WHERE Processstatus = 1
		AND IncludeBilling = 1

	UPDATE A
	SET A.IdWebsite = B.CorpIdWebsite
	FROM #Listing_PropertyWebsite A
	INNER JOIN CRM.dbo.Configuration_CorpRegionWebsiteMapping B ON A.IdWebsite = B.RegionIdWebsite

	INSERT INTO #TEMP (
		IdWebsite
		,[# of Property Website Created]
		,[# of Dedicated Domain Purchased]
		)
	SELECT IdWebsite
		,COUNT(IdWebsite)
		,SUM(CASE 
				WHEN ISNULL(InitialDedicatedDomain, '') = ''
					THEN 0
				ELSE 1
				END)
	FROM #Listing_PropertyWebsite
	WHERE DateCreated BETWEEN @StartDate
			AND @EndDate
	GROUP BY IdWebsite

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	----UPDATE THE CLIENT NAME
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	UPDATE #TEMP
	SET [Client Name] = b.Websitename
	FROM #TEMP a
	INNER JOIN [CRM].[dbo].vw_Admin_Website b ON a.IdWebsite = b.IdWebsite

	--WHERE a.IdWebsite not  like 'NUL%'
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	----GET THE ADDITIONAL DOMAIN DETAILS
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	SELECT IdWebsite
	INTO #Listing_PropertyWebsite_AdditionalDomain
	FROM [CRM].[dbo].Listing_PropertyWebsite_AdditionalDomain
	WHERE DateCreated BETWEEN @StartDate
			AND @EndDate

	UPDATE A
	SET A.IdWebsite = B.CorpIdWebsite
	FROM #Listing_PropertyWebsite_AdditionalDomain A
	INNER JOIN CRM.dbo.Configuration_CorpRegionWebsiteMapping B ON A.IdWebsite = B.RegionIdWebsite

	CREATE TABLE #TEMP1 (
		Id INT Identity
		,IdWebsite INT
		,[# of Additional Domain Purchased] NVARCHAR(500)
		)

	INSERT INTO #TEMP1 (
		IdWebsite
		,[# of Additional Domain Purchased]
		)
	SELECT IdWebsite
		,COUNT(*)
	FROM (
		SELECT IdWebsite
			,1 CNT
		FROM #Listing_PropertyWebsite_AdditionalDomain
		
		UNION ALL
		
		SELECT IdWebsite
			,1
		FROM #Listing_PropertyWebsite
		WHERE (
				DateCreated < @StartDate
				OR DateCreated > @EndDate
				)
			AND DateAddedInitialDedicatedDomain BETWEEN @StartDate
				AND @EndDate
			AND ISNULL(InitialDedicatedDomain, '') <> ''
		) A
	GROUP BY IdWebSite

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	---GET THE RENEWED DETAILS
	-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------	
	CREATE TABLE #TEMP2 (
		Id INT Identity
		,IdWebsite1 INT
		,[# of Property website renewed] NVARCHAR(500)
		,[# of Dedicated Domain renewed] NVARCHAR(500)
		)

	INSERT INTO #TEMP2 (
		IdWebsite1
		,[# of Property website renewed]
		,[# of Dedicated Domain renewed]
		)
	SELECT IdWebsite
		,SUM(CASE 
				WHEN (
						ISNULL(RenewedDate, '') <> ''
						AND ISNULL(WebsiteUrl, '') <> ''
						)
					THEN 1
				ELSE 0
				END)
		,SUM(CASE 
				WHEN (
						ISNULL(RenewedDate, '') <> ''
						AND ISNULL(DedicatedDomain, '') <> ''
						)
					THEN 1
				ELSE 0
				END)
	FROM #Listing_PropertyWebsite
	WHERE RenewedDate BETWEEN @StartDate
			AND @EndDate
	GROUP BY IdWebsite

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	----COMBINED BOTH THE TABLES
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	CREATE TABLE #TEMP3 (
		IdWebsite INT
		,[Client Name] VARCHAR(500)
		,[# of Property Website Created] INT
		,[# of Dedicated Domain Purchased] INT
		,[# of Additional Domain Purchased] INT
		,[# of Property website renewed] INT
		,[# of Dedicated Domain renewed] INT
		)

	INSERT INTO #TEMP3 (
		IdWebsite
		,[Client Name]
		,[# of Property Website Created]
		,[# of Dedicated Domain Purchased]
		,[# of Additional Domain Purchased]
		,[# of Property website renewed]
		,[# of Dedicated Domain renewed]
		)
	SELECT a.IdWebsite
		,[Client Name]
		,[# of Property Website Created]
		,[# of Dedicated Domain Purchased]
		,ISNULL([# of Additional Domain Purchased], 0)
		,[# of Property website renewed]
		,[# of Dedicated Domain renewed]
	FROM #TEMP a
	LEFT JOIN #TEMP1 b ON a.IdWebsite = b.IdWebsite
	LEFT JOIN #TEMP2 C ON A.IdWebsite = C.IdWebsite1

	CREATE TABLE #PropertyWebsiteFinal (
		IdWebsite INT
		,NewPropertyWebsites INT
		,RenewedPropertyWebsites INT
		,PropertyWebsites INT
		,NewDedicatedDomain INT
		,RenewedDedicatedDomain INT
		,DedicatedDomain INT
		)

	INSERT INTO #PropertyWebsiteFinal (
		IdWebsite
		,NewPropertyWebsites
		,RenewedPropertyWebsites
		,PropertyWebsites
		,NewDedicatedDomain
		,RenewedDedicatedDomain
		,DedicatedDomain
		)
	SELECT IdWebsite
		,ISNULL([# of Property Website Created], 0)
		,ISNULL([# of Property website renewed], 0)
		,ISNULL([# of Property Website Created], 0) + ISNULL([# of Property website renewed], 0)
		,ISNULL([# of Dedicated Domain Purchased], 0) + ISNULL([# of Additional Domain Purchased], 0)
		,ISNULL([# of Dedicated Domain renewed], 0)
		,ISNULL([# of Dedicated Domain Purchased], 0) + ISNULL([# of Additional Domain Purchased], 0) + ISNULL([# of Dedicated Domain renewed], 0)
	FROM #TEMP3 ---group by IdWebsite

	SELECT IdWebsite
		,COUNT(IdWebsite) AS TotalCount
	INTO #MLSCount
	FROM Cache_BillableItems
	WHERE [IssueType] LIKE '%Data Feed - Monthly Fee - MLS Feed%'
	GROUP BY IdWebsite

	SELECT IdWebsite
		,COUNT(IdWebsite) AS TotalCount
	INTO #ReverseFeedCount
	FROM Cache_BillableItems
	WHERE [IssueType] LIKE '%Data Feed - Monthly Fee - Reverse Feed%'
	GROUP BY IdWebsite

	CREATE TABLE #TotalMLSCount (
		IdWebsite INT PRIMARY KEY
		,TotalCount INT
		)

	INSERT INTO #TotalMLSCount (
		IdWebsite
		,TotalCount
		)
	SELECT A.IdWebsite
		,ISNULL(A.Total, 0) + ISNULL(B.TotalCount, 0) AS TotalCount
	FROM MLS_Count A
	LEFT JOIN #MLSCount B ON A.IdWebsite = B.IdWebsite

	INSERT INTO #TotalMLSCount (
		IdWebsite
		,TotalCount
		)
	SELECT A.IdWebsite
		,A.TotalCount AS TotalCount
	FROM #MLSCount A
	LEFT JOIN MLS_Count B ON A.IdWebsite = B.IdWebsite
	WHERE B.IdWebsite IS NULL

	SELECT ISNULL(a.IdWebsite, '') AS 'IdWebsite'
		,ISNULL(a.name, '') AS CustomerName
		,convert(VARCHAR, Convert(DATE, b.[Affinity Launch Date])) AS 'Affinity Launch Date'
		,c.AgentCount AS 'Agents'
		,'$' + Convert(VARCHAR, h.Monthly) AS 'SSL Monthly Fee'
		,
		---CASE WHEN ISNULL(i.website,'N')<>'N' THEN 'Y' ELSE  'N' END 
		ISNULL(i.Active, 'N') AS 'AAW'
		,d.PAWCount AS 'PAW'
		,e.TotalCount AS 'MLS'
		,j.TotalCount AS 'Reverse Feed'
		,convert(VARCHAR, convert(DATE, b.[Xcelerate Launch Date])) AS 'Xcelerate Launch Date'
		,f.TotalUser AS 'Xcelerate Active Users'
		,g.NewPropertyWebsites AS 'New Property Websites'
		,g.RenewedPropertyWebsites AS 'Renewed Property Websites'
		,g.PropertyWebsites AS 'Total Property Websites'
		,g.NewDedicatedDomain AS 'New Dedicated Domains'
		,g.RenewedDedicatedDomain AS 'Renewed Dedicated Domains'
		,g.DedicatedDomain AS 'Total Dedicated Domains'
	INTO #FinalData
	FROM #AllClient a
	LEFT JOIN #AllClientLaunchStatus b ON a.idlead = b.idlead
	LEFT JOIN #AgentCount c ON a.idwebsite = c.IdWebsite
	LEFT JOIN #PAWCount d ON a.idwebsite = d.idwebsite
	LEFT JOIN #TotalMLSCount e ON a.IdWebsite = e.idwebsite
	LEFT JOIN #ActiveCRMUsers f ON a.IdWebsite = f.Idwebsite
	LEFT JOIN #PropertyWebsiteFinal g ON a.IdWebsite = g.IdWebsite
	LEFT JOIN SSL_Billing h ON a.IdWebsite = h.IdWebsite
	LEFT JOIN Cache_AAWCount i ON a.IdWebsite = i.IdWebSite
	LEFT JOIN #ReverseFeedCount j ON a.IdWebsite = j.IdWebsite
	WHERE a.IdWebsite <> 0

	SELECT 
		*
	INTO #SPlit_CIRE_Region FROM(
	SELECT IdWebsite,Agents,PAW,MLS,[Reverse Feed],[Xcelerate Active Users],
	[New Property Websites], [Renewed Property Websites], [Total Property Websites],[New Dedicated Domains],[Renewed Dedicated Domains],
	[Total Dedicated Domains] FROM #FinalData
	WHERE IdWebsite = 170

	UNION ALL

	SELECT 170,Agents,PAW,MLS,[Reverse Feed],[Xcelerate Active Users],
	[New Property Websites], [Renewed Property Websites], [Total Property Websites],[New Dedicated Domains],[Renewed Dedicated Domains],
	[Total Dedicated Domains] FROM #FinalData
	WHERE IdWebsite = 617)dd
	
	;WITH CTE AS
	(
	SELECT IdWebsite,SUM(Agents) AS Agents,SUM(PAW) AS PAW,SUM(MLS) AS MLS,SUM([Reverse Feed]) AS [Reverse Feed],SUM([Xcelerate Active Users]) AS [Xcelerate Active Users],
	SUM([New Property Websites]) AS [New Property Websites], SUM([Renewed Property Websites]) AS [Renewed Property Websites], SUM([Total Property Websites]) AS [Total Property Websites],
	SUM([New Dedicated Domains]) AS [New Dedicated Domains],SUM([Renewed Dedicated Domains]) AS [Renewed Dedicated Domains],
	SUM([Total Dedicated Domains]) AS [Total Dedicated Domains]  FROM  #SPlit_CIRE_Region
	GROUP BY IdWebsite
	)
	, CTE1 AS
	(
	SELECT a.IdWebsite,b.CustomerName,b.[Affinity Launch Date],a.Agents,b.[SSL Monthly Fee],b.AAW,a.PAW,a.MLS,a.[Reverse Feed],b.[Xcelerate Launch Date],a.[Xcelerate Active Users],
	a.[New Property Websites], a.[Renewed Property Websites], a.[Total Property Websites],a.[New Dedicated Domains],a.[Renewed Dedicated Domains],
	a.[Total Dedicated Domains] 
	FROM CTE A
	LEFT JOIN #FinalData B
	ON a.IdWebsite  = b.IdWebsite
	WHERE B.IdWebsite = 170
	)
	SELECT IdWebsite,CustomerName,[Affinity Launch Date],Agents,[SSL Monthly Fee],AAW,PAW,MLS,[Reverse Feed],[Xcelerate Launch Date],[Xcelerate Active Users],
	[New Property Websites], [Renewed Property Websites], [Total Property Websites],[New Dedicated Domains],[Renewed Dedicated Domains],
	[Total Dedicated Domains] FROM CTE1
	
	UNION ALL

	SELECT IdWebsite,CustomerName,[Affinity Launch Date],Agents,[SSL Monthly Fee],AAW,PAW,MLS,[Reverse Feed],[Xcelerate Launch Date],[Xcelerate Active Users],
	[New Property Websites], [Renewed Property Websites], [Total Property Websites],[New Dedicated Domains],[Renewed Dedicated Domains],
	[Total Dedicated Domains] FROM #FinalData
	WHERE IdWebsite NOT IN(170,617,539)
	ORDER BY CustomerName


END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetMonthlyBillingReportSummary
	TO [crm]