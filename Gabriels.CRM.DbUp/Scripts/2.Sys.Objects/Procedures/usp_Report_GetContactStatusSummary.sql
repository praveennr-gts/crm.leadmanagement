SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetContactStatusSummary') IS NOT NULL
	DROP PROCEDURE usp_Report_GetContactStatusSummary
GO

CREATE PROCEDURE [dbo].[usp_Report_GetContactStatusSummary] @IdAccountGroup INT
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

	DECLARE @IdWebsite_Status INT = 0, @AccountHierarchy NVARCHAR(200)

	SELECT @IdWebsite_Status = ClientIdWebsite
			,@AccountHierarchy = AccountHierarchy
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
	CREATE TABLE #TempContactStatus (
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
		,[TOTAL_Network] INT
		,[TOTAL_Business] INT
		,[TOTAL_Hold] INT
		,[TOTAL_Total] INT
		)

	INSERT INTO #TempContactStatus
	SELECT LeadType = CASE 
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup = 10
					OR @IdAccountGroup = 279
					)
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup = 10
					OR @IdAccountGroup = 279
					)
				AND a.IdWebsite <> 180
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website' + ' SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup <> 10
					OR @IdAccountGroup <> 279
					)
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
		,[TOTAL_Network] = SUM(CASE b.IdContactStatus
				WHEN 91
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Business] = SUM(CASE b.IdContactStatus
				WHEN 92
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Hold] = SUM(CASE b.IdContactStatus
				WHEN 93
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Total] = SUM(1)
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
			OR b.AccountHierarchy LIKE @AccountHierarchy + '%'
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
	GROUP BY c.IdLeadType
		,CASE 
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup = 10
					OR @IdAccountGroup = 279
					)
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup = 10
					OR @IdAccountGroup = 279
					)
				AND a.IdWebsite <> 180
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website' + ' SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup <> 10
					OR @IdAccountGroup <> 279
					)
				THEN d.WebsiteName + ' Website'
			ELSE c.Name
			END
	ORDER BY CASE 
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup = 10
					OR @IdAccountGroup = 279
					)
				AND a.IdWebsite = 180
				THEN 'SothebysRealty.com'
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup = 10
					OR @IdAccountGroup = 279
					)
				AND a.IdWebsite <> 180
				THEN CAST(e.WebsiteName AS VARCHAR) + ' Website' + ' SIR Affiliate Network'
			WHEN c.Name = 'WEB'
				AND (
					@IdAccountGroup <> 10
					OR @IdAccountGroup <> 279
					)
				THEN d.WebsiteName + ' Website'
			ELSE c.Name
			END

	---Temp Table to get the available lead status for the site
	CREATE TABLE #TempStatus (
		IdContactStatus INT
		,Name VARCHAR(200)
		,[Key] VARCHAR(200)
		)

	INSERT INTO #TempStatus
	SELECT IdContactStatus
		,[Name]
		,[Key]
	FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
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
			,91
			,92
			,93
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
	WHERE Id = @Id_No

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

	---To display the report
	SELECT *
	FROM #TempContactStatus
	ORDER BY [TOTAL_Total] DESC
END
GO
GRANT EXEC
	ON [dbo].usp_Report_GetContactStatusSummary
	TO [crm]