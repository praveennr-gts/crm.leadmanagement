SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetStudioAdoption] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAgent NVARCharTVP READONLY
	,@IdRegion INT = NULL
	,@IdOffice VARCHAR(20) = NULL
	,@IdRole INT = NULL
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup1 INT = NULL
		,@IdAccount1 INT = NULL
		,@MonthStartDate DATETIME
		,@MonthEndDate DATETIME
	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		,RegionName VARCHAR(300)
		)
	DECLARE @DERegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdUser

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		,RegionName
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
		,C.RegionName
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	LEFT JOIN Regions C ON B.IdRegion = C.IdRegion
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	INSERT INTO @DERegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	INNER JOIN Regions C ON B.IdRegion = c.IdRegion
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND C.RegionName IN (
			'Brooklyn'
			,'Long Island'
			,'Westchester'
			,'Hamptons'
			)

	CREATE TABLE #AccountValues (
		IdNo INT IDENTITY(1, 1)
		,Value VARCHAR(50)
		)

	INSERT INTO #AccountValues (Value)
	SELECT Value
	FROM dbo.Split(@IdOffice, '^')

	SELECT @IdAccountGroup1 = Value
	FROM #AccountValues
	WHERE IdNo = 1

	SELECT @IdAccount1 = Value
	FROM #AccountValues
	WHERE IdNo = 2;

	WITH cte
	AS (
		SELECT DISTINCT R.RegionIdWebsite
			,R.RegionName
			,ROW_NUMBER() OVER (
				PARTITION BY A.IdAppuser ORDER BY RegionIdWebsite
				) rr
			,a.*
			,AH.RegionName AS [SelectedRegionName]
			,c.AccountAddress1 AS [OfficeName]
			,d.RoleName
		FROM [vw_AppUser_AppUserContexts] a
		INNER JOIN UserActivateDeactivateLogs UA ON A.IdAppUser = UA.IdAppuser
		INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		LEFT JOIN Cache_Accounts_LocationInfo c ON b.IdAccountGroup = c.IdAccountGroup
			AND c.IdAccount = b.IdAccount
		LEFT JOIN AppUser_Context_Roles ACR ON a.IdAppUserContext = ACR.IdAppUserContext
		LEFT JOIN Roles d ON ACR.IdRole = d.IdRole
		LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = b.IdAccountGroup
		LEFT JOIN @DERegionAccountHierarchy DAH ON DAH.IdAccountGroup = b.IdAccountGroup
			AND (
				b.AccountHierarchy LIKE DAH.AccountHierarchy + '/%'
				OR b.AccountHierarchy = DAH.AccountHierarchy
				)
		LEFT JOIN RegionAccountsLink RA ON (
				(
					b.IdAccount = RA.IdAccount
					OR b.IdParentAccount = RA.IdAccount
					)
				)
			AND b.IdAccountGroup = RA.IdAccountGroup
		LEFT JOIN Regions R ON R.IdRegion = RA.IdRegion
		LEFT JOIN RegionAccountsLink RACC ON (
				R.RegionIdWebsite IS NULL
				AND RACC.IdAccount = b.IdAccount
				)
			OR (
				R.RegionIdWebsite IS NOT NULL
				AND RACC.IdAccount = b.IdParentAccount
				)
		WHERE a.AccountHierarchy LIKE @AccountHierarchy + '%'
			AND a.DefaultContext = 1
			AND CONVERT(VARCHAR, UA.LoggedDate, 101) >= @StartDate
			AND CONVERT(VARCHAR, UA.LoggedDate, 101) <= @EndDate
			AND UA.Active = 'Y'
			AND UA.IdAppuser NOT IN (
				SELECT IdAppUser
				FROM UserActivateDeactivateLogs
				WHERE Active = 'N'
					AND CONVERT(VARCHAR, LoggedDate, 101) >= @StartDate
					AND CONVERT(VARCHAR, LoggedDate, 101) <= @EndDate
				)
			AND (
				ISNULL(@IdRegion, '') = ''
				OR (
					ISNULL(@IdRegion, '') <> ''
					AND (
						(
							AH.RegionName IN (
								'NewYork City'
								,'New York State'
								)
							AND (
								b.AccountHierarchy LIKE AH.AccountHierarchy + '/%'
								OR b.AccountHierarchy = AH.AccountHierarchy
								)
							AND DAH.AccountHierarchy IS NULL
							)
						OR (
							AH.RegionName NOT IN (
								'NewYork City'
								,'New York State'
								)
							AND (
								b.AccountHierarchy LIKE AH.AccountHierarchy + '/%'
								OR b.AccountHierarchy = AH.AccountHierarchy
								)
							)
						)
					)
				)
			AND a.IdAccount = ISNULL(@IdAccount1, a.IdAccount)
			AND (
				a.IdAgent IN (
					SELECT Value
					FROM @IdAgent
					)
				OR NOT EXISTS (
					SELECT 1
					FROM @IdAgent
					)
				)
			AND (
				ISNULL(@IdRole, '') = ''
				OR (
					ISNULL(@IdRole, '') <> ''
					AND ACR.IdRole = @IdRole
					)
				)
		)
	SELECT *
	INTO #AppUser
	FROM CTE
	WHERE rr = 1
	ORDER BY Idappuser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS LoginCount
		,CAST(NULL AS DATETIME) AS FirstLogin
		,0 AS UniqueLoginCount
	INTO #SSOLoginCount
	FROM #AppUser a
	INNER JOIN Log_IdentityProviderLoginRequest b ON a.IdAppUser = b.IdAppUser
	WHERE CONVERT(VARCHAR, b.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, b.DateCreated, 101) <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	DELETE
	FROM #SSOLoginCount
	WHERE LoginCount = 0

	DELETE
	FROM #AppUser
	WHERE IdAppUser NOT IN (
			SELECT IdAppuser
			FROM #SSOLoginCount
			)

	SELECT B.IdAppUser
		,CASE 
			WHEN CONVERT(VARCHAR, MIN(b.DateCreated), 101) <= @EndDate
				THEN MIN(b.DateCreated)
			END AS FirstLogin
	INTO #SSOFirstLoginDate
	FROM #AppUser a
	INNER JOIN Log_IdentityProviderLoginRequest b ON a.IdAppUser = b.IdAppUser
	GROUP BY B.IdAppUser

	UPDATE A
	SET A.FirstLogin = B.FirstLogin
		,A.UniqueLoginCount = CASE 
			WHEN (
					CONVERT(VARCHAR, B.FirstLogin, 101) >= @StartDate
					AND CONVERT(VARCHAR, B.FirstLogin, 101) <= @EndDate
					)
				THEN 1
			ELSE 0
			END
	FROM #SSOLoginCount A
	INNER JOIN #SSOFirstLoginDate B ON A.IdAppUser = B.IdAppUser

	CREATE TABLE #FinalTable (
		IdNo INT Identity(1, 1)
		,IdAppUser INT
		,AgentName VARCHAR(50)
		,Region VARCHAR(50)
		,Office VARCHAR(50)
		,RoleName VARCHAR(50)
		,TotalUniqueLogin VARCHAR(10)
		,TotalLogin INT
		,FirstLogin DATETIME
		)

	INSERT INTO #FinalTable
	VALUES (
		0
		,(
			SELECT Count(*)
			FROM #AppUser
			)
		,''
		,''
		,''
		,(
			SELECT sum(UniqueLoginCount)
			FROM #SSOLoginCount
			)
		,(
			ISNULL((
					SELECT sum(LoginCount)
					FROM #SSOLoginCount
					), 0)
			)
		,NULL
		)

	INSERT INTO #FinalTable (
		IdAppUser
		,AgentName
		,Region
		,Office
		,RoleName
		,TotalLogin
		,TotalUniqueLogin
		)
	SELECT IdAppUser
		,FirstName + ' ' + LastName
		,ISNULL(SelectedRegionName, RegionName)
		,OfficeName
		,RoleName
		,0
		,'No'
	FROM #AppUser
	ORDER BY FirstName + ' ' + LastName

	UPDATE a
	SET a.TotalLogin = a.TotalLogin + b.LoginCount
		,a.FirstLogin = b.FirstLogin
		,a.TotalUniqueLogin = CASE 
			WHEN b.UniqueLoginCount = 1
				THEN 'Yes'
			ELSE 'No'
			END
	FROM #FinalTable a
	INNER JOIN #SSOLoginCount b ON a.IdAppUser = b.IdAppUser

	SELECT AgentName AS [Username]
		,Region AS [Region]
		,Office AS [Office]
		,RoleName AS [Permission Level]
		,TotalUniqueLogin AS [Unique Login]
		,CONVERT(VARCHAR, FirstLogin, 1) AS [Unique Login Date]
		,TotalLogin AS [# Logins]
	FROM #FinalTable
	ORDER BY IdNo
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetStudioAdoption
	TO [crm]