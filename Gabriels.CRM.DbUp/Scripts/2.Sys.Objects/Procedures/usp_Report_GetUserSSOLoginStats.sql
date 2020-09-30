SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetUserSSOLoginStats') IS NOT NULL
	DROP PROCEDURE usp_Report_GetUserSSOLoginStats
GO

CREATE PROCEDURE [dbo].[usp_Report_GetUserSSOLoginStats] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATE
	,@EndDate DATE
AS
BEGIN
	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------
	DECLARE @PrimaryIdAccount INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdWebsite INT

	SET @EndDate = CASE 
			WHEN @StartDate = @EndDate
				THEN dateadd(dd, 1, @EndDate)
			ELSE @EndDate
			END

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUser = @IdUser
	AND IsActive = 1

	--------------------------------------------------------
	-- Temporary Tables
	--------------------------------------------------------
	CREATE TABLE #Users (
		[Name] VARCHAR(200)
		,[Email / User] VARCHAR(150)
		,[Last Login] DATETIME
		,[Login Count] INT
		,IdAppUser INT
		,[OfficeLocation] NVARCHAR(4000)
		)

	--------------------------------------------------------
	-- Get Primary IdAccount
	--------------------------------------------------------
	SELECT @PrimaryIdAccount = IdAccountPrimary
		,@IdWebsite = @IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	--------------------------------------------------------
	-- Get Users
	--------------------------------------------------------
	INSERT INTO #Users (
		[Name]
		,[Email / User]
		,[Last Login]
		,[Login Count]
		,IdAppUser
		,[OfficeLocation]
		)
	SELECT [Name] = CASE 
			WHEN ISNULL(x.FirstName, '') <> ''
				AND ISNULL(x.LastName, '') <> ''
				THEN x.LastName + ', ' + x.FirstName
			ELSE COALESCE(NULLIF(x.FirstName, ''), NULLIF(x.LastName, ''), '')
			END
		,[Email / User] = x.Email
		,[Last Login] = NULL
		,[Login Count] = 0
		,IdAppUser = x.IdAppUser
		,[OfficeLocation] = ISNULL(CL.AccountAddress1 + ISNULL(', ' + CL.AccountAddressCity, ''), CP.AccountName)
	FROM dbo.vw_AppUser_AppUserContexts x WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK) ON x.IdAccountGroup = cp.IdAccountGroup
		AND x.IdAccount = cp.IdAccount AND x.ActiveContext = 1
	LEFT JOIN Cache_Accounts_LocationInfo CL WITH (NOLOCK) ON CP.IdAccountGroup = CL.IdAccountGroup
		AND CP.IdAccount = CL.IdAccount
	LEFT JOIN Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cp.ClientIdWebSite = cwp.IdWebsite
	WHERE (
			cp.ClientIdWebSite = @IdWebsite
			AND cwp.IdWebsite IS NOT NULL
			)
		OR (
			cp.IdAccountGroup = @IdAccountGroup
			AND cwp.IdWebsite IS NULL
			AND cp.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		--------------------------------------------------------
		-- Get Login Information
		--------------------------------------------------------
		;

	WITH #LoginInfo
	AS (
		SELECT [Email / User] = a.[Email / User]
			,[Last Login] = MAX(b.DateCreated)
			,[Login Count] = COUNT(*)
		FROM #Users a
		INNER JOIN dbo.Log_IdentityProviderLoginRequest b ON a.IdAppUser = b.IdAppUser
		WHERE CAST(b.DateCreated AS DATE) >= @StartDate
			AND CAST(b.DateCreated AS DATE) <= @EndDate
		GROUP BY a.[Email / User]
		)
	UPDATE a
	SET [Last Login] = b.[Last Login]
		,[Login Count] = b.[Login Count]
	FROM #Users a
	INNER JOIN #LoginInfo b ON a.[Email / User] = b.[Email / User]

	--------------------------------------------------------
	-- Return Login Information
	--------------------------------------------------------
	SELECT [Name]
		,[Email / User]
		,[OfficeLocation] [Office Location]
		,[Last Login] = CONVERT(VARCHAR, [Last Login])
		,[Login Count]
	FROM #Users
	WHERE [Login Count] <> 0
	ORDER BY [Login Count] DESC
		,[Last Login] DESC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetUserSSOLoginStats
	TO [crm]