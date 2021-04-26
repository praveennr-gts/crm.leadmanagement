SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetPropertyWebsites_DeckerBullockSIR] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
AS
BEGIN
	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------
	DECLARE @IdWebsite INT
		,@Id VARCHAR(MAX)
		,@Id1 VARCHAR(MAX)
		,@Id2 VARCHAR(MAX)
		,@Id3 VARCHAR(MAX)
		,@IdAppuser INT

	SELECT @IdAppuser = IdAppuser
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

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
		,IdPropertyWebsite INT
		)

	--------------------------------------------------------
	-- Get Website Info
	--------------------------------------------------------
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
		,Idwebsite INT
		)

	INSERT INTO #RegionalAccount
	SELECT IdAccountGroup
		,IdAccount
		,WebsiteName
		,IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdWebsite = 561

	--------------------------------------------------------
	-- Get Property Websites
	--------------------------------------------------------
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
		,IdPropertyWebsite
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
		,IdPropertyWebsite = a.IdPropertyWebsite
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
	--GGSIR
	---------------------------------------------------------------------------------------------------------------
	SET @Id3 = (
			SELECT STUFF((
						SELECT ',' + CAST(IdAccount AS VARCHAR)
						FROM #RegionalAccount
						WHERE Idwebsite = 561
						FOR XML PATH('')
						), 1, 1, '')
			)

	------------------------------------------------------------------------------
	CREATE TABLE #GG (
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
		,[IdWeb] VARCHAR(500)
		,[Additional Domain] VARCHAR(500)
		,[Additional Domain Purchased Date] DATETIME
		,IdPropertyWebsite INT
		)

	INSERT INTO #GG (
		[Property Address]
		,[Property Website]
		,[IdListing]
		,[Date Created]
		,[Days Remaining]
		,[User Name]
		,[Password]
		,[Dedicated Domain]
		,[Date Expired]
		,[IdWeb]
		,[Additional Domain]
		,[Additional Domain Purchased Date]
		,IdPropertyWebsite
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
		,561
		,[Additional Domain]
		,[Additional Domain Purchased Date]
		,IdPropertyWebsite
	FROM #PropertyWebsites
	WHERE [Region_IdAccount] IN (
			SELECT VALUE
			FROM dbo.Split(@Id3, ',')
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
		,'<button data-action="PropertyWebsiteDelete" data-id="' + CONVERT(VARCHAR, IdPropertyWebsite) + '.' + CONVERT(VARCHAR, @IdAppuser) + '" class="btn btn-primary btn-reportAction">Delete</button>' AS [Action]
	FROM #GG
	ORDER BY CONVERT(DATE, [Date Created], 101) DESC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetPropertyWebsites_DeckerBullockSIR
	TO [crm]