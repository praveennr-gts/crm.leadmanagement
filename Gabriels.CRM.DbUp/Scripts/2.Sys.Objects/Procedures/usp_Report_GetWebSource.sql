SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetWebSource') IS NOT NULL
	DROP PROCEDURE usp_Report_GetWebSource
GO

CREATE PROCEDURE [dbo].[usp_Report_GetWebSource] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdLeadType INT = 0
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	DECLARE @IdWebsite_Status INT = 0

	SELECT @IdWebsite_Status = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite_Status
			)
		SET @IdWebsite_Status = 0

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	---Temp Result Table
	CREATE TABLE #TempContactStatus1 (
		LeadType VARCHAR(200)
		,[TOTAL_New] INT
		,[TOTAL_Engaged] INT
		,[TOTAL_Contacted] INT
		,[TOTAL_Hot] INT
		,[TOTAL_Warm] INT
		,[TOTAL_Cold] INT
		,[TOTAL_Closed] INT
		,[TOTAL_New - Verified] INT
		,[TOTAL_Dead] INT
		,[TOTAL_Deleted] INT
		,[TOTAL_Assigned] INT
		,[TOTAL_Assigned - Not Listed] INT
		,[TOTAL_Listed] INT
		,[TOTAL_Under Contract] INT
		,[TOTAL_Released] INT
		,[TOTAL_Bad] INT
		,[TOTAL_Nuture] INT
		,[TOTAL_Lost] INT
		,[TOTAL_WOA] INT
		,[TOTAL_Bogus] INT
		,[TOTAL_Total1] INT
		)

	--[TOTAL_AgentAssigned] int,[TOTAL_AgentUnAssigned] int,
	--[TOTAL_Rental] int,[TOTAL_Buyer] int,[TOTAL_Listings] int)
	INSERT INTO #TempContactStatus1
	SELECT LeadType = CASE 
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 452
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite NOT IN (
					452
					,180
					,0
					)
				THEN 'SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup <> 10
				THEN d.WebsiteName + ' Website'
			ELSE c.Name
			END
		,[TOTAL_New] = SUM(CASE b.IdContactStatus
				WHEN 10
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Engaged] = SUM(CASE b.IdContactStatus
				WHEN 20
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Contacted] = SUM(CASE b.IdContactStatus
				WHEN 21
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Hot] = SUM(CASE b.IdContactStatus
				WHEN 30
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Warm] = SUM(CASE b.IdContactStatus
				WHEN 40
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Cold] = SUM(CASE b.IdContactStatus
				WHEN 50
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Closed] = SUM(CASE b.IdContactStatus
				WHEN 60
					THEN 1
				ELSE 0
				END)
		,[TOTAL_New - Verified] = SUM(CASE b.IdContactStatus
				WHEN 80
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Dead] = SUM(CASE b.IdContactStatus
				WHEN 90
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Deleted] = SUM(CASE b.IdContactStatus
				WHEN 200
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Assigned] = SUM(CASE b.IdContactStatus
				WHEN 300
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Assigned - Not Listed] = SUM(CASE b.IdContactStatus
				WHEN 310
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Listed] = SUM(CASE b.IdContactStatus
				WHEN 320
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Under Contract] = SUM(CASE b.IdContactStatus
				WHEN 330
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Released] = SUM(CASE b.IdContactStatus
				WHEN 340
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Bad] = SUM(CASE b.IdContactStatus
				WHEN 400
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Nuture] = SUM(CASE b.IdContactStatus
				WHEN 410
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Lost] = SUM(CASE b.IdContactStatus
				WHEN 420
					THEN 1
				ELSE 0
				END)
		,[TOTAL_WOA] = SUM(CASE b.IdContactStatus
				WHEN 500
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Bogus] = SUM(CASE b.IdContactStatus
				WHEN 700
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Total1] = SUM(1)
	FROM dbo.Lead a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.LeadType c WITH (NOLOCK) ON a.IdLeadType = c.IdLeadType
	INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON b.IdAccountGroup = d.IdAccountGroup
		AND b.IdAccount = d.IdAccount
	LEFT JOIN dbo.vw_Admin_Website e WITH (NOLOCK) ON d.IdWebsite = e.IdWebSite
	LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND (
			b.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND (
			b.DateCreated BETWEEN @StartDate
				AND @EndDate
			)
		AND a.IdLeadType = (
			CASE @IdLeadType
				WHEN 0
					THEN a.IdLeadType
				ELSE @IdLeadType
				END
			)
		AND b.Active = 1
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND b.IdContactStatus NOT IN (
			10010
			,- 10
			)
	--AND c.IdLeadType <> 1070
	GROUP BY c.IdLeadType
		,CASE 
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 452
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite NOT IN (
					452
					,180
					,0
					)
				THEN 'SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup <> 10
				THEN d.WebsiteName + ' Website'
			ELSE c.Name
			END
	ORDER BY CASE 
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 452
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite NOT IN (
					452
					,180
					,0
					)
				THEN 'SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup <> 10
				THEN d.WebsiteName + ' Website'
			ELSE c.Name
			END

	-----------------------------------------------------------------------------------------------------------------------------
	SELECT DISTINCT A.Tag
		,B.IdContact
	INTO #ContactTag
	FROM ContactTag A WITH (NOLOCK)
	INNER JOIN Contact B WITH (NOLOCK) ON A.IdContact = B.IdContact
	WHERE B.IdAccountGroup = @IdAccountGroup
		AND (
			B.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND (
			B.DateCreated BETWEEN @StartDate
				AND @EndDate
			)
		AND A.Tag IN (
			'Rental'
			,'Buyer'
			,'Listing'
			)
		AND B.Active = 1
		AND ISNULL(A.Active, 1) = 1

	CREATE TABLE #TempContactStatus2 (
		LeadType1 VARCHAR(200)
		,[TOTAL_Agent Assigned] INT
		,[TOTAL_Agent UnAssigned] INT
		,[TOTAL_Rental] INT
		,[TOTAL_Buyer] INT
		,[TOTAL_Listings] INT
		)

	INSERT INTO #TempContactStatus2
	SELECT LeadType = CASE 
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 452
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite NOT IN (
					452
					,180
					,0
					)
				THEN 'SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup <> 10
				THEN d.WebsiteName + ' Website'
			ELSE c.Name
			END
		,[TOTAL_AgentAssigned] = SUM(CASE 
				WHEN (b.IdAgent = '')
					THEN 1
				ELSE 0
				END)
		,[TOTAL_AgentUnAssigned] = SUM(CASE 
				WHEN (b.IdAgent <> '')
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Rental] = SUM(CASE 
				WHEN (CT.tag = 'Rental')
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Buyer] = SUM(CASE 
				WHEN (CT.tag = 'Buyer')
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Listings] = SUM(CASE 
				WHEN (CT.tag = 'Listing')
					THEN 1
				ELSE 0
				END)
	--[TOTAL_Total2]					= SUM(1)
	FROM dbo.Lead a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	LEFT JOIN dbo.#ContactTag CT WITH (NOLOCK) ON B.IdContact = CT.IdContact
	INNER JOIN dbo.LeadType c WITH (NOLOCK) ON a.IdLeadType = c.IdLeadType
	INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON b.IdAccountGroup = d.IdAccountGroup
		AND b.IdAccount = d.IdAccount
	LEFT JOIN dbo.vw_Admin_Website e WITH (NOLOCK) ON d.IdWebsite = e.IdWebSite
	LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND (
			b.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND (
			b.DateCreated BETWEEN @StartDate
				AND @EndDate
			)
		AND a.IdLeadType = (
			CASE @IdLeadType
				WHEN 0
					THEN a.IdLeadType
				ELSE @IdLeadType
				END
			)
		AND b.Active = 1
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND b.IdContactStatus NOT IN (
			10010
			,- 10
			)
	--AND c.IdLeadType <> 1070
	GROUP BY c.IdLeadType
		,CASE 
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 452
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite NOT IN (
					452
					,180
					,0
					)
				THEN 'SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup <> 10
				THEN d.WebsiteName + ' Website'
			ELSE c.Name
			END
	ORDER BY CASE 
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite = 452
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup = 10
				AND a.IdWebsite NOT IN (
					452
					,180
					,0
					)
				THEN 'SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND @IdAccountGroup <> 10
				THEN d.WebsiteName + ' Website'
			ELSE c.Name
			END

	---------------------------------------------------------------------------------------------------------------------------
	SELECT *
	INTO #TempContactStatus
	FROM (
		SELECT A.*
			,B.*
		FROM #TempContactStatus1 A
		INNER JOIN #TempContactStatus2 B ON A.LeadType = B.LeadType1
		) dd

	ALTER TABLE #TempContactStatus ADD TOTAL_Total INT

	--Update #TempContactStatus SET TOTAL_Total = [TOTAL_Total1]+[TOTAL_Agent Assigned]+ [TOTAL_Agent UnAssigned]+[TOTAL_Rental]+[TOTAL_Buyer]+[TOTAL_Listings]
	---Temp Table to get the available lead status for the site
	CREATE TABLE #TempStatus (
		IdContactStatus INT
		,[Name] VARCHAR(200)
		)

	INSERT INTO #TempStatus
	SELECT IdContactStatus
		,[Name]
	FROM Configuration_ContactStatus WITH (NOLOCK)
	WHERE IdWebSite = @IdWebsite_Status

	ALTER TABLE #TempStatus ADD Updated_Name VARCHAR(200)

	UPDATE #TempStatus
	SET Updated_Name = 'TOTAL_' + name

	---Temp Table to get all the Lead Status
	CREATE TABLE #TempAvailableStatus (Updated_Status VARCHAR(200))

	INSERT INTO #TempAvailableStatus
	SELECT DISTINCT 'TOTAL_' + NAME
	FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
	WHERE IdContactStatus IN (
			10
			,20
			,30
			,40
			,50
			,60
			,80
			,200
			,90
			,21
			,300
			,310
			,320
			,330
			,340
			,400
			,410
			,420
			,500
			)

	---Temp Table to get the Lead Status column that are to be removed from the Temp Result Table
	CREATE TABLE #TempRemoveStatus (
		ID INT IDENTITY(1, 1)
		,Updated_Status VARCHAR(200)
		)

	INSERT INTO #TempRemoveStatus
	SELECT Updated_Status
	FROM #TempAvailableStatus
	WHERE Updated_Status NOT IN (
			SELECT Updated_Name
			FROM #TempStatus
			)

	DECLARE @Id_No INT
		,@Columnname NVARCHAR(500)
		,@Sql NVARCHAR(500)

	SELECT @Id_No = MIN(ID)
	FROM #TempRemoveStatus

	SELECT @Columnname = '[' + Updated_Status + ']'
	FROM #TempRemoveStatus
	WHERE id = @Id_No

	WHILE (
			SELECT MAX(ID)
			FROM #TempRemoveStatus
			) > @Id_No
	BEGIN
		SET @Id_No = @Id_No + 1

		SELECT @Columnname = @Columnname + ',[' + Updated_Status + ']'
		FROM #TempRemoveStatus
		WHERE id = @Id_No
	END

	---To Remove unwanted lead status from the result
	SET @SQL = 'alter table #TempContactStatus drop column ' + @Columnname

	EXEC sp_executesql @SQL

	ALTER TABLE #TempContactStatus

	DROP COLUMN LeadType1

	UPDATE #TempContactStatus
	SET TOTAL_Total = [TOTAL_Total1] --+[TOTAL_Agent Assigned]+ [TOTAL_Agent UnAssigned]+[TOTAL_Rental]+[TOTAL_Buyer]+[TOTAL_Listings]

	ALTER TABLE #TempContactStatus

	DROP COLUMN [TOTAL_Total1]

	---To display the report
	SELECT *
	FROM #TempContactStatus
	ORDER BY [TOTAL_Total] DESC
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetWebSource]
	TO [crm]