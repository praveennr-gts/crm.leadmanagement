SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetUserLoginStats') IS NOT NULL
	DROP PROCEDURE usp_Report_GetUserLoginStats
GO

CREATE PROCEDURE [dbo].[usp_Report_GetUserLoginStats]  
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT,
	@StartDate date,
	@EndDate Date
AS
BEGIN

	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------

	DECLARE @PrimaryIdAccount INT,
	@AccountHierarchy NVARCHAR(200),
	@IdWebsite INT

    SET @EndDate = CASE WHEN @StartDate = @EndDate THEN dateadd(dd,1,@EndDate) ELSE @EndDate END

	Select @AccountHierarchy = AccountHierarchy
	From dbo.vw_AppUser_AppUserContexts WITH(NOLOCK)
	Where IdAppUserContext = @IdUser
	--------------------------------------------------------
	-- Temporary Tables
	--------------------------------------------------------

	CREATE TABLE #Users
	(
		[Name] VARCHAR(200),
		[Email / User] VARCHAR(150),
		[Last Login] DATETIME,
		[Login Count] INT
	)


	--------------------------------------------------------
	-- Get Primary IdAccount
	--------------------------------------------------------

	SELECT @PrimaryIdAccount = IdAccountPrimary,
	@IdWebsite =ClientIdWebSite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount


	--------------------------------------------------------
	-- Get Users
	--------------------------------------------------------

	INSERT INTO #Users
	(
		[Name], [Email / User], [Last Login], [Login Count]
	)
	SELECT
		[Name]				= CASE WHEN ISNULL(x.FirstName,'') <> '' AND ISNULL(x.LastName,'') <> ''
										THEN x.LastName + ', ' + x.FirstName
								   ELSE COALESCE(NULLIF(x.FirstName,''), NULLIF(x.LastName,''), '')
								   END,
		[Email / User]		= x.Email,
		[Last Login]		= NULL,
		[Login Count]		= 0
	FROM dbo.vw_AppUser_AppUserContexts x WITH (NOLOCK)
	Inner Join Cache_ParentAccounts cp WITH (NOLOCK)
	on x.IdAccountGroup=cp.IdAccountGroup AND x.IdAccount=cp.IdAccount AND x.DefaultContext = 1
	Left Join Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK)
	on cp.ClientIdWebSite=cwp.IdWebsite
	Where (cp.ClientIdWebSite=@IdWebsite AND cwp.IdWebsite IS NOT NULL)
	OR (cp.IdAccountGroup=@IdAccountGroup AND cwp.IdWebsite IS NULL AND cp.AccountHierarchy LIKE @AccountHierarchy+'%')
        
	--------------------------------------------------------
	-- Get Login Information
	--------------------------------------------------------

	;WITH #LoginInfo AS
	(
		SELECT
			[Email / User]	= a.[Email / User],
			[Last Login]	= MAX(b.LoginDate),
			[Login Count]	= COUNT(*)
		FROM #Users a
			INNER JOIN dbo.Log_LoginRequest b
				ON a.[Email / User] = b.Email
		WHERE LoginDate  >= @StartDate AND LoginDate < @EndDate 
		GROUP BY a.[Email / User]
	)
	UPDATE a
	SET [Last Login]	= b.[Last Login],
		[Login Count]	= b.[Login Count]
	FROM #Users a
		INNER JOIN #LoginInfo b
			ON a.[Email / User] = b.[Email / User]


	--------------------------------------------------------
	-- Return Login Information
	--------------------------------------------------------
	
	SELECT
		[Name],
		[Email / User],
		[Last Login]		= CONVERT(VARCHAR,[Last Login]),
		[Login Count]
	FROM #Users
	where [Login Count]<>0
	ORDER BY [Login Count] DESC, [Last Login] DESC
	
	
END

GO

GRANT EXEC 
	ON [dbo].usp_Report_GetUserLoginStats
	TO [crm]