SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetPropertyWebsiteSummaryReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF ISNULL(@EndDate, '') = ''
		OR @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(ms, - 2, DATEADD(dd, 1, DATEDIFF(dd, 0, @StartDate)))
	END

	SET @EndDate = DATEADD(ms, - 2, DATEADD(dd, 1, DATEDIFF(dd, 0, @EndDate)))

	DECLARE @FinalData TABLE (
		Theme VARCHAR(100)
		,City VARCHAR(200)
		,STATE VARCHAR(200)
		,[Home Price] VARCHAR(100)
		,[Date Purchased] VARCHAR(200)
		)

	INSERT INTO @FinalData (
		Theme
		,City
		,STATE
		,[Home Price]
		,[Date Purchased]
		)
	SELECT D.ThemeName AS Theme
		,CASE 
			WHEN CHARINDEX(':', F.AddrCity) > 0
				THEN LEFT(F.AddrCity, CHARINDEX(':', F.AddrCity) - 1)
			ELSE F.AddrCity
			END AS City
		,CASE 
			WHEN CHARINDEX(':', F.AddrState) > 0
				THEN LEFT(F.AddrState, CHARINDEX(':', F.AddrState) - 1)
			ELSE F.AddrState
			END AS [State]
		,F.Price AS [Home Price]
		,A.DateCreated AS [Date Purchased]
	FROM Payments_Logs A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
		AND B.Active = 'Y'
		AND B.DefaultContext = 1
	INNER JOIN Listing_PropertyWebsite C WITH (NOLOCK) ON A.IdListing = C.IdListing
	INNER JOIN Configuration_PropertyWebsites_Themes D WITH (NOLOCK) ON C.IdTemplate = D.IdPropertyWebsiteTheme
		AND D.IdWebsite = @IdWebsite
	LEFT JOIN CRM_AffinityData.crm.SIR_Endeca_ListingsByIdWebsite E WITH (NOLOCK) ON C.IdListing = E.IdListing_Web
	LEFT JOIN CRM_AffinityData.crm.SIR_Endeca_Listings F WITH (NOLOCK) ON E.IdListing = F.IdListing
	WHERE A.IdPaymentType IN (
			5
			,6
			)
		AND A.PaymentStatus IN (
			'paid'
			,'canceled'
			)
		AND B.IdAccountGroup = @IdAccountGroup
		AND A.DateCreated >= @StartDate
		AND A.DateCreated <= @EndDate
	ORDER BY A.DateCreated DESC

	INSERT INTO @FinalData (
		Theme
		,City
		,STATE
		,[Home Price]
		,[Date Purchased]
		)
	SELECT ''
		,''
		,''
		,''
		,''
	
	UNION
	
	SELECT '<center><b>Azure Sky</b></center>'
		,'<center><b>Black Pearl</b></center>'
		,'<center><b>Blue Beam</b></center>'
		,'<center><b>Clear Blue</b></center>'
		,'<center><b>Night Fall</b></center>'

	SELECT ThemeName
		,Count(ThemeName) AS TotalCount
	INTO #ThemeCount
	FROM Payments_Logs A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
		AND B.Active = 'Y'
		AND B.DefaultContext = 1
	INNER JOIN Listing_PropertyWebsite C WITH (NOLOCK) ON A.IdListing = C.IdListing
	INNER JOIN Configuration_PropertyWebsites_Themes D WITH (NOLOCK) ON C.IdTemplate = D.IdPropertyWebsiteTheme
		AND D.IdWebsite = @IdWebsite
	WHERE A.IdPaymentType IN (
			5
			,6
			)
		AND A.PaymentStatus IN (
			'paid'
			,'canceled'
			)
		AND B.IdAccountGroup = @IdAccountGroup
		AND A.DateCreated >= @StartDate
		AND A.DateCreated <= @EndDate
	GROUP BY ThemeName

	DECLARE @ThemeCount1 INT = 0
		,@ThemeCount2 INT = 0
		,@ThemeCount3 INT = 0
		,@ThemeCount4 INT = 0
		,@ThemeCount5 INT = 0

	SELECT @ThemeCount1 = TotalCount
	FROM #ThemeCount
	WHERE ThemeName = 'Azure Sky'

	SELECT @ThemeCount2 = TotalCount
	FROM #ThemeCount
	WHERE ThemeName = 'Black Pearl'

	SELECT @ThemeCount3 = TotalCount
	FROM #ThemeCount
	WHERE ThemeName = 'Blue Beam'

	SELECT @ThemeCount4 = TotalCount
	FROM #ThemeCount
	WHERE ThemeName = 'Clear Blue'

	SELECT @ThemeCount5 = TotalCount
	FROM #ThemeCount
	WHERE ThemeName = 'Night Fall'

	INSERT INTO @FinalData (
		Theme
		,City
		,STATE
		,[Home Price]
		,[Date Purchased]
		)
	SELECT '<center>' + CONVERT(VARCHAR, @ThemeCount1) + '</center>'
		,'<center>' + CONVERT(VARCHAR, @ThemeCount2) + '</center>'
		,'<center>' + CONVERT(VARCHAR, @ThemeCount3) + '</center>'
		,'<center>' + CONVERT(VARCHAR, @ThemeCount4) + '</center>'
		,'<center>' + CONVERT(VARCHAR, @ThemeCount5) + '</center>'

	SELECT ISNULL(Theme, '') AS Theme
		,ISNULL(City, '') AS City
		,ISNULL(STATE, '') AS State
		,ISNULL([Home Price], '') AS [Home Price]
		,ISNULL([Date Purchased], '') AS [Date Purchased]
	FROM @FinalData
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetPropertyWebsiteSummaryReport
	TO [crm]