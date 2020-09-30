SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetAgentLoginContactStatusReport') IS NOT NULL
	DROP PROCEDURE usp_GetAgentLoginContactStatusReport
GO

CREATE PROCEDURE [dbo].[usp_GetAgentLoginContactStatusReport] @IdAccountGroup INT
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
	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdUser

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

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
	WHERE IdNo = 2

	SELECT a.*
	INTO #AppUser
	FROM [vw_AppUser_AppUserContexts] a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = b.IdAccountGroup
	WHERE a.RecordType = 2
		AND a.AccountHierarchy LIKE @AccountHierarchy + '%'
		AND a.Active = 'Y'
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND b.AccountHierarchy LIKE AH.AccountHierarchy + '%'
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

	---Select * from #AppUser
	SELECT a.Email
		,a.IdAppUser
		,Count(*) AS LoginCount
	INTO #LoginCount
	FROM #AppUser a
	INNER JOIN Log_LoginRequest b ON a.Email = b.Email
	WHERE b.LoginDate >= @StartDate
		AND b.LoginDate <= @EndDate
	GROUP BY a.Email
		,a.IdAppUser

	--Select a.Email,a.IdAppUser,Count(*) as LoginCount INTO #SSOLoginCount
	--	From #AppUser a
	--	Inner Join Log_IdentityProviderLoginRequest b
	--	On a.IdAppUser=b.IdAppUser
	--	Where b.datecreated  >= @StartDate
	--AND b.datecreated <= @EndDate
	--Group By a.Email,a.IdAppUser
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

	CREATE TABLE #ContactStatus (
		ContactStatusName VARCHAR(200)
		,IdContactStatus INT PRIMARY KEY
		)

	INSERT INTO #ContactStatus
	SELECT DISTINCT Name
		,IdContactStatus
	FROM Configuration_ContactStatus
	WHERE Name IN (
			'New'
			,'Hot'
			,'Warm'
			,'Cold'
			,'Closed'
			,'Network'
			,'Business'
			,'Hold'
			)

	SELECT a.Email
		,a.IdAppUser
		,b.IdContactStatus
		,c.ContactStatusName
		,Count(*) AS ContactCount
	INTO #ContactCountWithStatus
	FROM #AppUser a
	INNER JOIN Contact B ON a.IdAgent = b.IdAgent
	INNER JOIN #ContactStatus C ON b.IdContactStatus = c.IdContactStatus
	WHERE b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
		AND b.IdAccountGroup = @IdAccountGroup
		AND b.Active = 1
	GROUP BY a.Email
		,a.IdAppUser
		,b.IdContactStatus
		,c.ContactStatusName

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
		,Count(*) AS ListingAlertCount
	INTO #ListingAlert
	FROM #AppUser a
	INNER JOIN Campaign B ON a.IdAppUser = b.IdAppUser
	WHERE IdCampaignType = 10
		AND b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate
		AND b.Active = 'Y'
	GROUP BY a.Email
		,a.IdAppUser

	CREATE TABLE #FinalTable (
		IdNo INT Identity(1, 1)
		,IdAppUser INT
		,AgentName VARCHAR(50)
		,TotalLogin INT
		,TotalContacts INT
		,TotalNew INT
		,TotalHot INT
		,TotalWarm INT
		,TotalCold INT
		,TotalClosed INT
		,TotalNetwork INT
		,TotalBusiness INT
		,TotalHold INT
		,TotalTags INT
		,TotalListingAlert INT
		)

	INSERT INTO #FinalTable
	VALUES (
		0
		,(
			SELECT Count(*)
			FROM #AppUser
			)
		,(
			SELECT sum(LoginCount)
			FROM #LoginCount
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCount
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCountWithStatus
			WHERE ContactStatusName = 'New'
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCountWithStatus
			WHERE ContactStatusName = 'Hot'
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCountWithStatus
			WHERE ContactStatusName = 'Warm'
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCountWithStatus
			WHERE ContactStatusName = 'Cold'
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCountWithStatus
			WHERE ContactStatusName = 'Closed'
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCountWithStatus
			WHERE ContactStatusName = 'Network'
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCountWithStatus
			WHERE ContactStatusName = 'Business'
			)
		,(
			SELECT sum(ContactCount)
			FROM #ContactCountWithStatus
			WHERE ContactStatusName = 'Hold'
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

	INSERT INTO #FinalTable (
		IdAppUser
		,AgentName
		)
	SELECT IdAppUser
		,FirstName + ' ' + LastName
	FROM #AppUser
	ORDER BY FirstName + ' ' + LastName

	UPDATE #FinalTable
	SET TotalLogin = 0
	WHERE ISNULL(TotalLogin, 0) = 0

	UPDATE a
	SET a.TotalLogin = a.TotalLogin + b.LoginCount
	FROM #FinalTable a
	INNER JOIN #LoginCount b ON a.IdAppUser = b.IdAppUser

	--Update a
	--set a.TotalLogin=a.TotalLogin+b.LoginCount
	--from #FinalTable a
	--inner join #SSOLoginCount b
	--on a.IdAppUser=b.IdAppUser
	UPDATE a
	SET a.TotalContacts = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCount b ON a.IdAppUser = b.IdAppUser

	UPDATE a
	SET a.TotalNew = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCountWithStatus b ON a.IdAppUser = b.IdAppUser
		AND b.ContactStatusName = 'New'

	UPDATE a
	SET a.TotalHot = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCountWithStatus b ON a.IdAppUser = b.IdAppUser
		AND b.ContactStatusName = 'Hot'

	UPDATE a
	SET a.TotalWarm = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCountWithStatus b ON a.IdAppUser = b.IdAppUser
		AND b.ContactStatusName = 'warm'

	UPDATE a
	SET a.Totalcold = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCountWithStatus b ON a.IdAppUser = b.IdAppUser
		AND b.ContactStatusName = 'cold'

	UPDATE a
	SET a.Totalclosed = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCountWithStatus b ON a.IdAppUser = b.IdAppUser
		AND b.ContactStatusName = 'closed'

	UPDATE a
	SET a.Totalnetwork = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCountWithStatus b ON a.IdAppUser = b.IdAppUser
		AND b.ContactStatusName = 'network'

	UPDATE a
	SET a.TotalBusiness = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCountWithStatus b ON a.IdAppUser = b.IdAppUser
		AND b.ContactStatusName = 'Business'

	UPDATE a
	SET a.TotalHold = b.ContactCount
	FROM #FinalTable a
	INNER JOIN #ContactCountWithStatus b ON a.IdAppUser = b.IdAppUser
		AND b.ContactStatusName = 'Hold'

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
	SELECT AgentName AS [Total Users/AgentName]
		,TotalLogin AS [# of Log Ins]
		,TotalContacts AS [# of Contacts]
		,TotalNew AS [# New]
		,TotalHot AS [# Hot]
		,TotalWarm AS [# Warm]
		,TotalCold AS [# Cold]
		,TotalClosed AS [# Closed]
		,TotalNetwork AS [# Network]
		,TotalBusiness AS [# Business]
		,TotalHold AS [# Hold]
		,TotalTags AS [# Tags]
		,TotalListingAlert AS [# Listing Alert]
	FROM #FinalTable
	ORDER BY IdNo
END
GO

GRANT EXEC
	ON [dbo].usp_GetAgentLoginContactStatusReport
	TO [crm]