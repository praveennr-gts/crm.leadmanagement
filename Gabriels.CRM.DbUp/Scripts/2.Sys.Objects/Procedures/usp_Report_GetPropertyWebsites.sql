SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetPropertyWebsites] @IdAccountGroup INT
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
		,@IdAppuser INT
		,@RecordType INT
		,@AccountHierarchy NVARCHAR(400)
		,@IdAgent NVARCHAR(400)
	DECLARE @TeamUsers TABLE (IdAppUser INT)

	SET @EndDate = CASE 
			WHEN ISNULL(@EndDate, '') <> ''
				THEN DATEADD(D, 1, @EndDate)
			END

	SELECT @IdAppuser = IdAppuser
		,@RecordType = RecordType
		,@AccountHierarchy = AccountHierarchy
		,@IdAgent = IdAgent
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	INSERT INTO @TeamUsers (IdAppUser)
	SELECT a.IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts a
	INNER JOIN TeamAgentAssociation b ON a.IdAgent = b.IdAgent
	INNER JOIN Team c ON b.IdTeam = c.IdTeam
	WHERE c.Active = 'Y'
		AND a.Active = 'Y'
		AND a.DefaultContext = 1
		AND b.IdTeam IN (
			SELECT IdTeam
			FROM TeamAgentAssociation
			WHERE IdAgent = @IdAgent
				AND IsTeamLeader = 'Y'
			)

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
		,[IdPropertyWebsite] INT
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
		,[IdPropertyWebsite]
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
		,[IdPropertyWebsite] = a.IdPropertyWebsite
	FROM dbo.Listing_PropertyWebsite a WITH (NOLOCK)
	INNER JOIN (
		SELECT IdPropertyWebsite
			,IdAppuser
			,ROW_NUMBER() OVER (
				PARTITION BY IdPropertyWebsite ORDER BY IdRequest DESC
				) AS RowNo
		FROM PropertyWebsiteRequest WITH (NOLOCK)
		) e ON A.IdPropertyWebsite = e.IdPropertyWebsite
		AND RowNo = 1
	INNER JOIN vw_AppUser_AppUserContexts f WITH (NOLOCK) ON f.IdAppUser = e.IdAppUser
		AND f.DefaultContext = 1
	LEFT JOIN dbo.RecordLookup b WITH (NOLOCK) ON a.IdListing = b.IdRecord
	LEFT JOIN Configuration_CorpRegionWebsiteMapping g WITH (NOLOCK) ON g.CorpIdWebsite = @IdWebsite
	LEFT JOIN dbo.vw_PersistentRecords_Listings c WITH (NOLOCK) ON c.IdWebsite = g.RegionIdWebsite
		AND c.IdRecord_Web = a.IdListing
	LEFT JOIN dbo.Listing_PropertyWebsite_AdditionalDomain d WITH (NOLOCK) ON a.IdListing = d.IdListing
	WHERE (a.IdListing LIKE CONVERT(VARCHAR, g.RegionIdWebsite) + '-l-%' OR a.IdListing LIKE CONVERT(VARCHAR, @IdWebsite) + '-l-%')
		AND a.ProcessStatus = 1
		AND (
			(
				f.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND @RecordType <> 2
				)
			OR (
				f.IdAppUser = @IdAppuser
				AND @RecordType = 2
				)
			OR f.IdAppUser IN (
				SELECT IdAppUser
				FROM @TeamUsers
				)
			)
		AND a.DateCreated BETWEEN ISNULL(@StartDate, a.DateCreated)
			AND ISNULL(@EndDate, a.DateCreated)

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
		,'<button data-action="PropertyWebsiteDelete" data-id="' + CONVERT(VARCHAR, IdPropertyWebsite) + '.' + CONVERT(VARCHAR, @IdAppuser) + '" class="btn btn-blue btn-reportAction">Delete</button>' AS [Action]
	FROM #PropertyWebsites
	ORDER BY [Days Remaining]
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetPropertyWebsites
	TO [crm]