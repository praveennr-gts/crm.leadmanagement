SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetPropertyWebsitesRenewal] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
AS
BEGIN
	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------
	DECLARE @IdWebsite INT

	SET @EndDate = CASE 
			WHEN ISNULL(@EndDate, '') <> ''
				THEN DATEADD(D, 1, @EndDate)
			END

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
		,[Additional Domain] VARCHAR(500)
		,[Additional Domain Purchased Date] DATETIME
		,[Renewed Date] DATETIME
		)

	--------------------------------------------------------
	-- Get Website Info
	--------------------------------------------------------
	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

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
		,[Renewed Date]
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
		,[User Name] = a.Username
		,[Password] = a.Password
		,[Dedicated Domain] = ISNULL(a.DedicatedDomain, '')
		,[Date Expired] = a.DateExpired
		,[Additional Domain] = d.DomainName
		,[Additional Domain Purchased Date] = d.DateCreated
		,[Renewed Date] = a.RenewedDate
	FROM dbo.Listing_PropertyWebsite a WITH (NOLOCK)
	LEFT JOIN dbo.RecordLookup b WITH (NOLOCK) ON a.IdListing = b.IdRecord
	LEFT JOIN dbo.vw_PersistentRecords_Listings c WITH (NOLOCK) ON c.IdWebsite = @IdWebsite
		AND c.IdRecord_Web = a.IdListing
	LEFT JOIN dbo.Listing_PropertyWebsite_AdditionalDomain d WITH (NOLOCK) ON a.IdListing = d.IdListing
	WHERE a.IdListing LIKE CONVERT(VARCHAR, @IdWebsite) + '-l-%'
		AND a.ProcessStatus = 1
		AND a.RenewedDate BETWEEN ISNULL(@StartDate, a.RenewedDate)
			AND ISNULL(@EndDate, a.RenewedDate)

	--------------------------------------------------------
	-- Return Property Websites
	--------------------------------------------------------
	SELECT [Property Address] = '<a href="/ListingDetail/' + [IdListing] + '">' + [Property Address] + '</a>'
		,[Property Website]
		,
		--[User Name],
		--[Password],
		[Dedicated Domain]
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
		,[Additional Domain]
		,[Additional Domain Purchased Date]
		,[Renewed Date]
	FROM #PropertyWebsites
	ORDER BY [Days Remaining]
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetPropertyWebsitesRenewal
	TO [crm]

