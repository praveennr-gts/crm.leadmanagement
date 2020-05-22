SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetPropertyWebsiteBilling') IS NOT NULL
	DROP PROCEDURE usp_Report_GetPropertyWebsiteBilling
GO

CREATE PROCEDURE [dbo].[usp_Report_GetPropertyWebsiteBilling] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	SET @EndDate = DATEADD(dd, 1, @EndDate)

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

	INSERT INTO #TEMP (
		IdWebsite
		,[# of Property Website Created]
		,[# of Dedicated Domain Purchased]
		)
	SELECT LEFT(a.IdListing, 3)
		,COUNT(IdPropertyWebsite)
		,SUM(CASE 
				WHEN ISNULL(initialdedicateddomain, '') = ''
					THEN 0
				ELSE 1
				END)
	FROM [CRM].[dbo].Listing_PropertyWebsite a
	--LEFT JOIN [CRM].[dbo].Listing_PropertyWebsite_AdditionalDomain b
	--ON a.IdListing = b.IdListing AND LEFT(a.IdListing, 3)= b.IdWebsite
	WHERE a.DateCreated BETWEEN @StartDate
			AND @EndDate
		AND Processstatus = 1
		AND IncludeBilling = 1
	--AND b.DateCreated BETWEEN @StartDate AND @EndDate
	GROUP BY LEFT(a.IdListing, 3)

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	----UPDATE THE CLIENT NAME
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	UPDATE #TEMP
	SET [Client Name] = b.Websitename
	FROM #TEMP a
	INNER JOIN [CRM].[dbo].vw_Admin_Website b ON a.IdWebsite = b.IdWebSite

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	----GET THE ADDITIONAL DOMAIN DETAILS
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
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
		FROM [CRM].[dbo].Listing_PropertyWebsite_AdditionalDomain
		WHERE DateCreated BETWEEN @StartDate
				AND @EndDate
		
		UNION ALL
		
		SELECT LEFT(IdListing, 3)
			,1
		FROM [CRM].[dbo].Listing_PropertyWebsite
		WHERE (
				DateCreated < @StartDate
				OR DateCreated > @EndDate
				)
			AND DateAddedInitialDedicatedDomain BETWEEN @StartDate
				AND @EndDate
			AND ISNULL(InitialDedicatedDomain, '') <> ''
			AND Processstatus = 1
			AND IncludeBilling = 1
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
	SELECT LEFT(IdListing, 3)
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
	FROM [CRM].[dbo].Listing_PropertyWebsite
	WHERE RenewedDate BETWEEN @StartDate
			AND @EndDate
		AND Processstatus = 1
		AND IncludeBilling = 1
	GROUP BY LEFT(IdListing, 3)

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	----COMBINED BOTH THE TABLES
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	CREATE TABLE #TEMP3 (
		IdWebsite INT
		,[Client Name] VARCHAR(500)
		,[# of Property Website Created] INT
		,[# of Dedicated Domain Purchased] NVARCHAR(500)
		,[# of Additional Domain Purchased] NVARCHAR(500)
		,[# of Property website renewed] NVARCHAR(500)
		,[# of Dedicated Domain renewed] NVARCHAR(500)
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

	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	----FINAL OUTPUT
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	SELECT [IdWebsite]
		,[Client Name]
		,[# of Property Website Created]
		,[# of Dedicated Domain Purchased]
		,[# of Additional Domain Purchased]
		,[# of Property website renewed]
		,[# of Dedicated Domain renewed]
	FROM #TEMP3
	ORDER BY CAST(IdWebsite AS INT)
		,[# of Property Website Created] ASC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetPropertyWebsiteBilling
	TO [crm]