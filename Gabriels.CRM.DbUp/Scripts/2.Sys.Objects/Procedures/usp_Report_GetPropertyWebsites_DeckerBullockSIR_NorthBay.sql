SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetPropertyWebsites_DeckerBullockSIR_NorthBay] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
AS
BEGIN
	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------
	DECLARE @IdWebsite INT
		,@Id1 VARCHAR(MAX)

	--------------------------------------------------------
	-- Temporary Tables
	--------------------------------------------------------
	CREATE TABLE #PropertyWebsites (
		[Property Address] VARCHAR(MAX)
		,[Property Website] VARCHAR(MAX)
		,[IdListing] VARCHAR(50)
		,[Date Created] DATETIME
		,[Days Remaining] INT
		,[User Name] VARCHAR(500)
		,[Password] VARCHAR(500)
		,[Dedicated Domain] VARCHAR(500)
		,[Date Expired] DATETIME
		,[IdListing_Temp] VARCHAR(50)
		,[Region_IdAccount] VARCHAR(500)
		,[Additional Domain] VARCHAR(500)
		,[Additional Domain Purchased Date] DATETIME
		)

	--------------------------------------------------------
	-- Get Website Info
	--------------------------------------------------------
	SET @IdAccount = 83246

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	----------------------------------------------------
	--- Regional Wise Get IdAccount
	-----------------------------------------------------
	CREATE TABLE #RegionalAccount (
		Id INT Identity
		,IdAccountGroup INT
		,IdAccount INT
		,WebsiteName VARCHAR(300)
		)

	INSERT INTO #RegionalAccount
	SELECT IdAccountGroup
		,IdAccount
		,WebsiteName
	FROM Cache_ParentAccounts
	WHERE IdWebsite = 561

	--------------------------------------------------------
	-- Get Property Websites
	--------------------------------------------------------
	--Note: "Days Remaining" indicates how many more days the website will remain active (Start Date + 6 Months - Today)
	INSERT INTO #PropertyWebsites (
		[Property Address]
		,[Property Website]
		,[IdListing]
		,[Date Created]
		,[Days Remaining]
		,[User Name]
		,[Password]
		,[Dedicated Domain]
		,[Date Expired]
		,[Additional Domain]
		,[Additional Domain Purchased Date]
		)
	SELECT [Property Address] = COALESCE(NULLIF(b.Title, ''), NULLIF(c.[Address], ''), '')
		,[Property Website] = a.WebsiteUrl
		,[IdListing] = a.IdListing
		,[Date Created] = a.DateCreated
		,[Days Remaining] = CASE 
			WHEN DATEDIFF(DAY, GETDATE(), a.DateExpired) < 0
				THEN 0
			ELSE DATEDIFF(DAY, GETDATE(), a.DateExpired)
			END
		,[User Name] = ISNULL(a.Username, '')
		,[Password] = ISNULL(a.Password, '')
		,[Dedicated Domain] = ISNULL(a.DedicatedDomain, '')
		,[Date Expired] = a.DateExpired
		,[Additional Domain] = d.DomainName
		,[Additional Domain Purchased Date] = d.DateCreated
	--[Region_IdAccount] = REPLACE( REPLACE(a.IdListing, SUBSTRING(REPLACE(a.IdListing,'561-l-',''), CHARINDEX('-','70255-5kx6pt'), LEN('70255-5kx6pt')),''),'561-l-','')
	FROM dbo.Listing_PropertyWebsite a WITH (NOLOCK)
	LEFT JOIN dbo.RecordLookup b WITH (NOLOCK) ON a.IdListing = b.IdRecord
	LEFT JOIN dbo.vw_PersistentRecords_Listings c WITH (NOLOCK) ON c.IdWebsite = @IdWebsite
		AND c.IdRecord_Web = a.IdListing
	LEFT JOIN dbo.Listing_PropertyWebsite_AdditionalDomain d WITH (NOLOCK) ON a.IdListing = d.IdListing
	WHERE a.IdListing LIKE '561-l-%'
		AND a.ProcessStatus = 1

	UPDATE #PropertyWebsites
	SET [IdListing_Temp] = REPLACE([IdListing], '561-l-', '')

	UPDATE #PropertyWebsites
	SET [Region_IdAccount] = REPLACE([IdListing_Temp], SUBSTRING([IdListing_Temp], CHARINDEX('-', [IdListing_Temp]), LEN([IdListing_Temp])), '')

	---------------------------------------------------------------------------------------------------------------
	--North Bay
	---------------------------------------------------------------------------------------------------------------	
	SET @Id1 = (
			SELECT STUFF((
						SELECT ',' + CAST(IdAccount AS VARCHAR)
						FROM #RegionalAccount
						WHERE IdAccount IN (
								98
								,517
								,632
								,702
								,907
								,2152
								,2196
								,3266
								,3313
								,3501
								,3927
								,4019
								,4208
								,4381
								,4887
								,83362
								,83363
								)
						FOR XML PATH('')
						), 1, 1, '')
			)

	CREATE TABLE #Marin (
		Id INT Identity
		,[Property Address] VARCHAR(500)
		,[Property Website] VARCHAR(500)
		,[IdListing] VARCHAR(500)
		,[Date Created] DATETIME
		,[Days Remaining] INT
		,[User Name] VARCHAR(500)
		,[Password] VARCHAR(500)
		,[Dedicated Domain] VARCHAR(500)
		,[Date Expired] DATETIME
		,[Additional Domain] VARCHAR(500)
		,[Additional Domain Purchased Date] DATETIME
		)

	INSERT INTO #Marin (
		[Property Address]
		,[Property Website]
		,[IdListing]
		,[Date Created]
		,[Days Remaining]
		,[User Name]
		,[Password]
		,[Dedicated Domain]
		,[Date Expired]
		,[Additional Domain]
		,[Additional Domain Purchased Date]
		)
	SELECT [Property Address]
		,[Property Website]
		,[IdListing]
		,[Date Created]
		,[Days Remaining]
		,[User Name]
		,[Password]
		,[Dedicated Domain]
		,[Date Expired]
		,[Additional Domain]
		,[Additional Domain Purchased Date]
	FROM #PropertyWebsites
	WHERE [Region_IdAccount] IN (
			SELECT VALUE
			FROM dbo.Split(@Id1, ',')
			)

	--------------------------------------------------------
	-- Return Property Websites
	--------------------------------------------------------
	SELECT [Property Address] = '<a href="/ListingDetail/' + [IdListing] + '">' + [Property Address] + '</a>'
		,[Property Website]
		,[User Name]
		,[Password]
		,[Dedicated Domain]
		,[Date Created] = CONVERT(VARCHAR, [Date Created], 101)
		,[Days Remaining]
		,[Date Expired] = CASE 
			WHEN DATEDIFF(dd, getdate(), [Date Expired]) <= 30
				AND DATEDIFF(dd, getdate(), [Date Expired]) > 15
				THEN '<table><tr><td style="color:#FFFFFF;" bgcolor="#337ca1">' + CONVERT(VARCHAR, [Date Expired], 101) + '</td></tr></table>'
			WHEN DATEDIFF(dd, getdate(), [Date Expired]) <= 15
				AND DATEDIFF(dd, getdate(), [Date Expired]) > 0
				THEN '<table><tr><td style="color:#FFFFFF;" bgcolor="#eea236">' + CONVERT(VARCHAR, [Date Expired], 101) + '</td></tr></table>'
			WHEN getdate() > [Date Expired]
				THEN '<table><tr><td style="color:#FFFFFF;" bgcolor="#b75959">' + CONVERT(VARCHAR, [Date Expired], 101) + '</td></tr></table>'
			ELSE CONVERT(VARCHAR, [Date Expired], 101)
			END
		,[IdListing]
		,[Additional Domain]
		,[Additional Domain Purchased Date]
	FROM #Marin
	ORDER BY CONVERT(DATE, [Date Created], 101) DESC
END
GO

GRANT EXEC
	ON usp_Report_GetPropertyWebsites_DeckerBullockSIR_NorthBay
	TO CRM