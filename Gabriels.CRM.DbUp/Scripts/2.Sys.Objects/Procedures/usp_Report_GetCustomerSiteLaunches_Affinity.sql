SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_GetCustomerSiteLaunches_Affinity] --434,435,'','2017-01-01','2017-10-24'
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	-------------------------------------------------------------------------
	-- Temp Tables
	-------------------------------------------------------------------------
	CREATE TABLE #SiteLaunches (
		[IdWebsite] INT
		,[Site] VARCHAR(500)
		,[Launch Date] DATE
		,[IdAgent] VARCHAR(50)
		,[IM] VARCHAR(150)
		,[Affinity] INT
		)

	--[Xcelerate] INT
	-------------------------------------------------------------------------
	-- Clean Dates
	-------------------------------------------------------------------------
	--IF @StartDate = @EndDate
	--	BEGIN
	SET @EndDate = DATEADD(D, 1, @EndDate)

	--END
	-------------------------------------------------------------------------
	-- Get Site Launches
	-------------------------------------------------------------------------
	INSERT INTO #SiteLaunches (
		[IdWebsite]
		,[Site]
		,[Launch Date]
		,[IdAgent]
		,[IM]
		,[Affinity] --, [Xcelerate]
		)
	SELECT [IdWebsite] = ISNULL(a.IdWebsite, '')
		,[Site] = ISNULL(d.FirstName, '') + ' ' + ISNULL(d.Lastname, '')
		,[Launch Date] = b.DateCreated
		,[IdAgent] = ISNULL(a.IdAgent_SIM, '')
		,[IM] = LTRIM(RTRIM(ISNULL(e.AgentNameFirst, '') + ' ' + ISNULL(e.AgentNameLast, ' ')))
		,[Affinity] = ISNULL(a.Powering_Affinity, 0)
	FROM dbo.GTS_CustomerInfo a
	INNER JOIN dbo.GTS_CustomerLaunch b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Lead c ON a.IdLead = c.IdLead
	INNER JOIN dbo.Contact d ON c.IdContact = d.IdContact
	LEFT JOIN dbo.Cache_Agent e ON a.IdAgent_SIM = e.IdAgent
		AND e.IdAccountGroup = 434
		AND e.IdAccount = 435
	WHERE b.IdLaunchStatus = 1000 --Site Launched
		AND b.DateCreated >= @StartDate
		AND b.DateCreated < @EndDate
		------------------------------------------------------------------------------------------------------------
		;

	WITH CTE
	AS (
		SELECT [IdWebsite]
			,[Site]
			,[Launch Date]
			,[IdAgent]
			,[IM]
			,[Affinity]
			,ROW_NUMBER() OVER (
				PARTITION BY [Launch Date] ORDER BY [Launch Date]
				) rr
		FROM #SiteLaunches
		)
	SELECT *
	INTO #TEST
	FROM (
		SELECT *
		FROM CTE
		) dd

	ALTER TABLE #TEST ADD ORDERWISE INT

	UPDATE #TEST
	SET ORDERWISE = RIGHT(SUBSTRING(CAST([Launch Date] AS VARCHAR), 1, 7), 2)

	------------------------------------------------------------------------------------------------------------
	CREATE TABLE #TEST1 (
		Id INT Identity
		,Site VARCHAR(500)
		,LaunchDate DATE
		,Affinity VARCHAR(300)
		,OrderWise INT
		)

	INSERT INTO #TEST1
	SELECT Site
		,[Launch date]
		,Affinity
		,OrderWise
	FROM #test
	ORDER BY orderwise

	CREATE TABLE #Final_Output (
		[Site] VARCHAR(500)
		,LaunchDate VARCHAR(10)
		,Affinity VARCHAR(300)
		)

	CREATE TABLE #OrderWise (
		Id INT Identity
		,Orderwise INT
		)

	INSERT INTO #OrderWise
	SELECT DISTINCT OrderWise
	FROM #TEST1
	ORDER BY OrderWise

	CREATE TABLE #Import_Data (
		Id INT Identity
		,Site VARCHAR(500)
		,LaunchDate DATE
		,Affinity VARCHAR(300)
		)

	---------------------------------------------------------------------------------------------------------------------
	DECLARE @MINID INT
		,@MAXID INT
		,@SITE VARCHAR(500)
		,@LaunchDate DATE
		,@Affinity VARCHAR(300)
		,@OrderWise INT
		,@SUB VARCHAR(100)
		,@Min_OrderId INT
		,@Max_OrderId INT
		,@Date_Name VARCHAR(300)
		,@SUB1 VARCHAR(100)

	SELECT @MINID = MIN(ID)
		,@MAXID = MAX(ID)
	FROM #test1

	SELECT @Min_OrderId = MIN(ID)
		,@Max_OrderId = MAX(ID)
	FROM #OrderWise

	--select *  from #OrderWise
	WHILE @Min_OrderId <= @Max_OrderId
	BEGIN
		TRUNCATE TABLE #Import_Data

		SET @SUB = '(SUBTOTAL)'
		SET @SUB1 = '(Affinity)'
		SET @OrderWise = (
				SELECT OrderWise
				FROM #OrderWise
				WHERE Id = @Min_OrderId
				)

		INSERT INTO #Import_Data (
			Site
			,LaunchDate
			,Affinity
			)
		SELECT Site
			,LaunchDate
			,Affinity
		FROM #TEST1
		WHERE OrderWise = @OrderWise
		ORDER BY LaunchDate

		SET @LaunchDate = (
				SELECT MAX(LaunchDate)
				FROM #TEST1
				WHERE OrderWise = @OrderWise
				)
		SET @Date_Name = (
				SELECT DATENAME(MM, @LaunchDate)
				)

		INSERT INTO #Final_Output
		SELECT '<span style="font-size: 15px;color: #3692BB;"><b>' + @Date_Name + '</b></span>'
			,@SUB
			,@SUB1

		INSERT INTO #Final_Output
		SELECT Site
			,LaunchDate
			,'$' + CONVERT(VARCHAR(50), [Affinity])
		FROM #Import_Data
		ORDER BY LaunchDate

		UPDATE #Final_Output
		SET LaunchDate = REPLACE(LaunchDate, '(SUBTOTAL)', '')

		UPDATE #Final_Output
		SET Affinity = REPLACE(Affinity, '(Affinity)', '')

		SET @Min_OrderId = @Min_OrderId + 1
	END

	------------------------------------------------------------------------------------------------------------------
	-- Final Output
	--------------------------------------------------------------------------------------------------------------------
	SELECT [Site] = [Site]
		,[Launch Date] = CONVERT(VARCHAR(50), [LaunchDate], 101)
		,[Affinity] = [Affinity]
	FROM #Final_Output
END
GO

GRANT EXEC
	ON usp_Report_GetCustomerSiteLaunches_Affinity
	TO CRM