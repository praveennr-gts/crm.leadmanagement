SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetAgentLoginContactStatusReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAgent NVARCharTVP READONLY
	,@IdRegion INT = NULL
	,@IdOffice VARCHAR(20) = NULL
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
				PARTITION BY IdAppuser ORDER BY RegionIdWebsite
				) rr
			,a.*
			,AH.RegionName AS [SelectedRegionName]
		FROM [vw_AppUser_AppUserContexts] a
		INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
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
		WHERE a.RecordType = 2
			AND a.AccountHierarchy LIKE @AccountHierarchy + '/%'
			AND a.Active = 'Y'
			AND a.DefaultContext = 1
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
		)
	SELECT *
	INTO #AppUser
	FROM CTE
	WHERE rr = 1
	ORDER BY Idappuser

	---Select * from #AppUser
	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS LoginCount
		,MAX(b.LoginDate) AS LastLogin
		,0 AS CurrentMonthLoginCount
	INTO #LoginCount
	FROM #AppUser a
	INNER JOIN Log_LoginRequest b ON a.Email = b.Email
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS LoginCount
	INTO #CurrentMonthLogin
	FROM #AppUser a
	INNER JOIN Log_LoginRequest b ON a.Email = b.Email
	WHERE b.LoginDate >= @StartDate
		AND b.LoginDate <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	UPDATE A
	SET A.CurrentMonthLoginCount = B.LoginCount
	FROM #LoginCount A
	INNER JOIN #CurrentMonthLogin B ON A.Email = B.Email
		AND A.IdAppUser = B.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS LoginCount
		,MAX(b.datecreated) AS LastLogin
		,0 AS CurrentMonthLoginCount
		,0 AS UniqueLoginCount
		,0 AS CurrentMonthUniqueLoginCount
	INTO #SSOLoginCount
	FROM #AppUser a
	INNER JOIN Log_IdentityProviderLoginRequest b ON a.IdAppUser = b.IdAppUser
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS LoginCount
	INTO #CurrentMonthSSOLoginCount
	FROM #AppUser a
	INNER JOIN Log_IdentityProviderLoginRequest b ON a.IdAppUser = b.IdAppUser
	WHERE b.datecreated >= @StartDate
		AND b.datecreated <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	UPDATE #SSOLoginCount
	SET UniqueLoginCount = CASE 
			WHEN LoginCount > 0
				THEN 1
			END

	UPDATE A
	SET A.CurrentMonthLoginCount = B.LoginCount
		,A.CurrentMonthUniqueLoginCount = CASE 
			WHEN B.LoginCount > 0
				THEN 1
			END
	FROM #SSOLoginCount A
	INNER JOIN #CurrentMonthSSOLoginCount B ON A.Email = B.Email
		AND A.IdAppUser = B.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS ContactCount
	INTO #ContactCount
	FROM #AppUser a
	INNER JOIN Contact B ON a.IdAgent = b.IdAgent
	WHERE b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
		AND b.IdAccountGroup = @IdAccountGroup
		AND b.Active = 1
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS TagCount
	INTO #ContactTag
	FROM #AppUser a
	INNER JOIN Configuration_Tags B ON a.IdAppUser = b.IdAppUser
	GROUP BY a.Email
		,a.IdAppUser

	SELECT a.Email
		,a.IdAppUser
		,Count(DISTINCT C.IdCampaign) AS ListingAlertCount
	INTO #ListingAlert
	FROM #AppUser a WITH (NOLOCK)
	INNER JOIN Campaign B WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN [ext].[vw_ListingAlerts] C WITH (NOLOCK) ON C.IdAppUser = B.IdAppUser
	INNER JOIN [ext].[vw_Campaign_Leads] cl WITH (NOLOCK) ON cl.IdCampaign =C.IdCampaign
	INNER JOIN dbo.Lead l WITH (NOLOCK) ON cl.IdLead = l.IdLead
	INNER JOIN dbo.Contact ct WITH (NOLOCK) ON l.IdContact = ct.IdContact
	WHERE B.IdCampaignType = 10
		AND ct.IdAgent = a.IdAgent
		AND b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
		AND b.Active = 'Y'
	GROUP BY a.Email
		,a.IdAppUser

	CREATE TABLE #FinalTable (
		IdNo INT Identity(1, 1)
		,IdAppUser INT
		,AgentName VARCHAR(50)
		,Region VARCHAR(50)
		,TotalUniqueLogin VARCHAR(10)
		,TotalLogin INT
		,CurrentMonthUniqueLogin VARCHAR(10)
		,CurrentMonthLogin INT
		,LastLogin DATETIME
		,TotalContacts INT
		,TotalTags INT
		,TotalListingAlert INT
		)

	INSERT INTO #FinalTable
	VALUES (
		NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		)

	INSERT INTO #FinalTable
	VALUES (
		0
		,('Totals')
		,''
		,(
			SELECT sum(UniqueLoginCount)
			FROM #SSOLoginCount
			)
		,(
			(
				ISNULL((
						SELECT sum(LoginCount)
						FROM #LoginCount
						), 0)
				) + (
				ISNULL((
						SELECT sum(LoginCount)
						FROM #SSOLoginCount
						), 0)
				)
			)
		,(
			SELECT sum(CurrentMonthUniqueLoginCount)
			FROM #SSOLoginCount
			)
		,(
			(
				ISNULL((
						SELECT sum(CurrentMonthLoginCount)
						FROM #LoginCount
						), 0)
				) + (
				ISNULL((
						SELECT sum(CurrentMonthLoginCount)
						FROM #SSOLoginCount
						), 0)
				)
			)
		,NULL
		,(
			SELECT sum(ContactCount)
			FROM #ContactCount
			)
		,(
			SELECT sum(TagCount)
			FROM #ContactTag
			)
		,(
			SELECT sum(ListingAlertCount)
			FROM #ListingAlert
			)
		)

	INSERT INTO #FinalTable
	VALUES (
		NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		)

	INSERT INTO #FinalTable (
		IdAppUser
		,AgentName
		,Region
		,TotalLogin
		,TotalUniqueLogin
		,CurrentMonthLogin
		,CurrentMonthUniqueLogin
		,TotalContacts
		,TotalTags
		,TotalListingAlert
		)
	SELECT IdAppUser
		,FirstName + ' ' + LastName
		,ISNULL(SelectedRegionName, RegionName)
		,0
		,'No'
		,0
		,'No'
		,0
		,0
		,0
	FROM #AppUser
	ORDER BY FirstName + ' ' + LastName

	UPDATE a
	SET a.TotalLogin = a.TotalLogin + b.LoginCount
		,a.CurrentMonthLogin = a.CurrentMonthLogin + b.CurrentMonthLoginCount
		,a.LastLogin = b.LastLogin
	FROM #FinalTable a
	INNER JOIN #LoginCount b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.TotalLogin = a.TotalLogin + b.LoginCount
		,a.CurrentMonthLogin = a.CurrentMonthLogin + b.CurrentMonthLoginCount
		,a.LastLogin = b.LastLogin
		,a.TotalUniqueLogin = CASE 
			WHEN b.UniqueLoginCount = 1
				THEN 'Yes'
			ELSE 'No'
			END
		,a.CurrentMonthUniqueLogin = CASE 
			WHEN b.CurrentMonthUniqueLoginCount = 1
				THEN 'Yes'
			ELSE 'No'
			END
	FROM #FinalTable a
	INNER JOIN #SSOLoginCount b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.TotalContacts = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCount b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.TotalListingAlert = b.ListingAlertCount
	FROM #FinalTable a
	INNER JOIN #ListingAlert b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.TotalTags = b.TagCount
	FROM #FinalTable a
	INNER JOIN #ContactTag b ON a.IdAppUser = b.IdAppUser

	--Create Table #FinalTable(IdNo INT Identity(1,1),IdAppUser INT,AgentName VARCHAR(50),TotalLogin INT,TotalContacts INT,TotalNew INT,TotalHot INT,
	--TotalWarm INT,TotalCold INT,TotalClosed INT,
	--TotalNetwork INT,TotalBusiness INT,TotalHold INT,TotalTags INT,TotalListingAlert INT)
	SELECT AgentName AS [Agent Name]
		,Region AS [Region]
		,TotalUniqueLogin AS [# Unique Log Ins]
		,TotalLogin AS [# of Log Ins]
		,CurrentMonthUniqueLogin AS [# Current Month Unique Log Ins]
		,CurrentMonthLogin AS [# Current Month Log Ins]
		,CONVERT(VARCHAR, LastLogin, 1) AS [Last Log In]
		,TotalContacts AS [# of Contacts]
		,TotalTags AS [# of Tags]
		,TotalListingAlert AS [# of Unique Listing Alerts]
	FROM #FinalTable
	ORDER BY IdNo
END
GO

GRANT EXEC
	ON [dbo].usp_GetAgentLoginContactStatusReport
	TO [crm]