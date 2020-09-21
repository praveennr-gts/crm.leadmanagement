SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetDailyLogin') IS NOT NULL
	DROP PROCEDURE usp_Report_GetDailyLogin
GO

CREATE PROCEDURE [dbo].[usp_Report_GetDailyLogin] @IdAccountGroup INT = NULL
	,@IdAccount INT = NULL
	,@IdUser INT = NULL
	,@StartDate DATE = NULL
	,@EndDate DATE = NULL
AS
BEGIN
	DECLARE @FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@ToAddress VARCHAR(4000) = 'gts.xcelerate@gmail.com'
		,@CCAddress VARCHAR(4000) = 'praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net,tmorgan@GABRIELS.NET'
		,@Subject VARCHAR(200) = 'Daily User Login Report'
		,@Body NVARCHAR(MAX) = ''

	---------------------------------------------------------------------------------------------------
	-- Adjust Dates
	---------------------------------------------------------------------------------------------------
	IF @StartDate IS NULL
	BEGIN
		SET @StartDate = CONVERT(DATE, DATEADD(DAY, - 1, GETDATE()))
	END

	IF @EndDate IS NULL
		OR DATEDIFF(D, @StartDate, @EndDate) <= 0
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	--------------------------------------------------------------------------------------------------------
	--------------------------------------------------------------------------------------------------------
	CREATE TABLE #USER_LOGINS (
		[Login Date] DATETIME
		,[Broker Name] VARCHAR(300)
		,[Agent First Name] VARCHAR(100)
		,[Agent Last Name] VARCHAR(100)
		,[Email] VARCHAR(500)
		,IdWebsite VARCHAR(500)
		,WebsiteName VARCHAR(500)
		)

	------------------------------------------------------------------------------------------------------------
	--Move the Get App User Logins to TEMP Table
	------------------------------------------------------------------------------------------------------------
	INSERT INTO #USER_LOGINS (
		[Login Date]
		,[Broker Name]
		,[Agent First Name]
		,[Agent Last Name]
		,[Email]
		,IdWebsite
		,WebsiteName
		)
	SELECT [Login Date] = CONVERT(VARCHAR, b.LoginDate, 20)
		,[Broker Name] = ISNULL(c.AccountName, '')
		,[Agent First Name] = ISNULL(a.FirstName, '')
		,[Agent Last Name] = ISNULL(a.LastName, '')
		,Email = ISNULL(a.Email, '')
		,IdWebsite = ISNULL(c.IdWebsite, '')
		,WebsiteName = ISNULL(c.WebsiteName, '')
	FROM [CRM].[dbo].[vw_AppUser_AppUserContexts] a WITH (NOLOCK)
	INNER JOIN [CRM].[dbo].[Log_LoginRequest] b WITH (NOLOCK) ON a.Email = b.Email
	LEFT JOIN [CRM].[dbo].[Cache_ParentAccounts] c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	WHERE a.IdAccountGroup = a.IdAccountGroup
		AND a.IdAccount = a.IdAccount
		AND b.LoginDate >= @StartDate
		AND b.LoginDate < @EndDate
		AND A.Email <> 'xcelerate-admin'
	ORDER BY b.LoginDate
		-----------------------------------------------------------------------------------------------------------------
		--GET THE DAILY LOGIN USERS COUNT
		-----------------------------------------------------------------------------------------------------------------
		;

	WITH CTE
	AS (
		SELECT DISTINCT [Broker Name]
			,[Agent First Name] + ' ' + [Agent Last Name] AS [Login Users]
			,1 AS [Total User Login Count]
			,COUNT(CAST([Login Date] AS DATE)) AS Total_Login_Attempts
			,Idwebsite
			,WebsiteName
			,ROW_NUMBER() OVER (
				PARTITION BY [Broker Name] ORDER BY [Broker Name] DESC
				) rr
		FROM #USER_LOGINS
		GROUP BY [Broker Name]
			,[Agent First Name] + ' ' + [Agent Last Name]
			,Idwebsite
			,WebsiteName
		)
	SELECT *
	INTO #USER_LOGIN_COUNT
	FROM (
		SELECT *
		FROM CTE
		WHERE rr >= 1
		) k

	------------------------------------------------------------------------------------------------------------------------
	--- NEW TEMP TABLES
	------------------------------------------------------------------------------------------------------------------------	
	CREATE TABLE #BROKER_NAME (
		ID INT IDENTITY(1, 1)
		,[broker Name] VARCHAR(200)
		)

	CREATE TABLE #USER_LOGIN_COUNT_TEMP (
		ID INT IDENTITY(1, 1)
		,[Broker Name] VARCHAR(200)
		,[Login Users] VARCHAR(200)
		,[Total User Login Count] INT
		,Total_Login_Attempts INT
		,Total INT
		,OVERALL_LOGIN_ATTEMPTS VARCHAR(100)
		,IdWebsite VARCHAR(100)
		,WebsiteName VARCHAR(100)
		)

	CREATE TABLE #Login_User_Report (
		[Broker Name] VARCHAR(200)
		,[Login Name] VARCHAR(200)
		,[Total User Login Count] INT
		,[Total Number Of Logins] VARCHAR(200)
		)

	INSERT INTO #BROKER_NAME
	SELECT DISTINCT [broker Name]
	FROM #USER_LOGIN_COUNT

	CREATE TABLE #IdWebsite (
		ID INT IDENTITY(1, 1)
		,[IdWebsite] VARCHAR(200)
		,Websitename VARCHAR(200)
		)

	INSERT INTO #IdWebsite (
		[IdWebsite]
		,Websitename
		)
	SELECT DISTINCT [IdWebsite]
		,Websitename
	FROM #USER_LOGIN_COUNT
	ORDER BY IdWebsite

	-----------------------------------------------------------------------------------------------------------------------------
	-- GET USERS LOGIN INFORMATION
	-----------------------------------------------------------------------------------------------------------------------------
	DECLARE @MINID INT
		,@MAXID INT
		,@IdWebsite VARCHAR(200)
		,@SUM_TOTAL VARCHAR(100)
		,@SUB VARCHAR(100)
		,@websitename VARCHAR(100)
		,@SUM_Tot_User VARCHAR(100)

	SELECT @MINID = MIN(ID)
		,@MAXID = MAX(ID)
	FROM #IdWebsite

	WHILE @MINID <= @MAXID
	BEGIN
		SELECT @IdWebsite = [IdWebsite]
		FROM #IdWebsite
		WHERE ID = @MINID

		SELECT @websitename = WEBSITENAME
		FROM #IdWebsite
		WHERE ID = @MINID

		TRUNCATE TABLE #USER_LOGIN_COUNT_TEMP

		SET @SUB = '(SubTotal)'

		INSERT INTO #USER_LOGIN_COUNT_TEMP ([Login Users])
		VALUES (@SUB)

		INSERT INTO #USER_LOGIN_COUNT_TEMP (
			[WebsiteName]
			,[Login Users]
			,[Total User Login Count]
			,Total_Login_Attempts
			,Total
			,IdWebsite
			)
		SELECT DISTINCT @websitename
			,[Login Users]
			,[Total User Login Count]
			,[Total_Login_Attempts]
			,rr
			,IdWebsite
		FROM #USER_LOGIN_COUNT
		WHERE [IdWebsite] = @IdWebsite
		ORDER BY [Total_Login_Attempts] DESC

		UPDATE #USER_LOGIN_COUNT_TEMP
		SET [Login Users] = CASE 
				WHEN ([Login Users] NOT LIKE '%(SubTotal)%')
					THEN [Login Users]
				ELSE [Login Users]
				END
		WHERE [WebsiteName] = @websitename

		UPDATE #USER_LOGIN_COUNT_TEMP
		SET [Broker Name] = CASE 
				WHEN ([Login Users] = @SUB)
					THEN @websitename
				ELSE ISNULL(NULL, '')
				END

		UPDATE #USER_LOGIN_COUNT_TEMP
		SET TOTAL_LOGIN_ATTEMPTS = 0
		FROM #USER_LOGIN_COUNT_TEMP
		WHERE [TOTAL_LOGIN_ATTEMPTS] IS NULL

		SELECT @SUM_TOTAL = SUM(TOTAL_LOGIN_ATTEMPTS)
		FROM #USER_LOGIN_COUNT_TEMP

		UPDATE #USER_LOGIN_COUNT_TEMP
		SET TOTAL_LOGIN_ATTEMPTS = @SUM_TOTAL
		FROM #USER_LOGIN_COUNT_TEMP
		WHERE [Login Users] = @SUB

		SELECT @SUM_Tot_User = SUM([Total User Login Count])
		FROM #USER_LOGIN_COUNT_TEMP

		UPDATE #USER_LOGIN_COUNT_TEMP
		SET [Total User Login Count] = @SUM_Tot_User
		FROM #USER_LOGIN_COUNT_TEMP
		WHERE [Login Users] = @SUB

		UPDATE #USER_LOGIN_COUNT_TEMP
		SET OVERALL_LOGIN_ATTEMPTS = TOTAL_LOGIN_ATTEMPTS
		FROM #USER_LOGIN_COUNT_TEMP

		UPDATE #USER_LOGIN_COUNT_TEMP
		SET OVERALL_LOGIN_ATTEMPTS = CASE 
				WHEN ([Login Users] LIKE '%(SubTotal)%')
					THEN [OVERALL_LOGIN_ATTEMPTS]
				ELSE [OVERALL_LOGIN_ATTEMPTS]
				END

		INSERT INTO #Login_User_Report
		SELECT [Broker Name]
			,[Login Users]
			,[Total User Login Count]
			,[OVERALL_LOGIN_ATTEMPTS]
		FROM #USER_LOGIN_COUNT_TEMP

		SET @MINID = @MINID + 1
	END

	UPDATE #Login_User_Report
	SET [Login Name] = REPLACE([Login Name], '(SubTotal)', '')

	--UPDATE #Login_User_Report SET [Total User Login Count] = REPLACE([Total User Login Count],'NULL',0)
	--------------------------------------------------------------------------------------------------
	--- GET SUMMARY INFORMATION
	--------------------------------------------------------------------------------------------------
	SET @BODY = '<html><body><table>'
	SET @BODY = @BODY + '<tr><th>Broker Name</th><th>Login Name</th><th>Total User Login Count</th><th>Total Number Of Logins</th></tr>'

	SELECT @BODY = @BODY + CASE 
			WHEN ISNULL([Broker Name], '') != ''
				THEN '<tr bgcolor="Lightgrey" color:"BLACK"><td><strong>' + [Broker Name] + '</strong></td><td><strong><center>' + [Login Name] + '</center></strong></td><td><strong><center>' + CAST([Total User Login Count] AS VARCHAR) + '</center></strong></td><td><strong><center>' + [Total Number Of Logins] + '</center></strong></td></tr>'
			ELSE '<tr><td><center>' + [Broker Name] + '</center></td><td><center>' + [Login Name] + '</center></td><td><center>' + CAST([Total User Login Count] AS VARCHAR) + '</center></td><td><center>' + [Total Number Of Logins] + '</center></td></tr>'
			END
	FROM #Login_User_Report

	SET @BODY = @Body + '</table></body></html>'

	INSERT INTO crm.dbo.Queue_Email (
		FromAddress
		,ReplyToAddress
		,ToAddress
		,CCAddress
		,BCCAddress
		,[Subject]
		,Body
		,Headers
		,Attachments
		,DateCreated
		,IdSMTPConfig
		)
	VALUES (
		@FromAddress
		,''
		,@ToAddress
		,''
		,@CCAddress
		,@Subject
		,@Body
		,''
		,''
		,GETDATE()
		,100
		)
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetDailyLogin]
	TO [crm]