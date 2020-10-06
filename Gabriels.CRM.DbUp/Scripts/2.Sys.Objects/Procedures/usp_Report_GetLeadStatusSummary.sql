SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetLeadStatusSummary') IS NOT NULL
	DROP PROCEDURE usp_Report_GetLeadStatusSummary
GO

CREATE PROCEDURE [dbo].[usp_Report_GetLeadStatusSummary] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdLeadType INT = 0
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @AgentFlag BIT = 0
		,@AccountHierarchy NVARCHAR(200)

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	DECLARE @IdWebsite_Status INT = 0

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite_Status = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite_Status
			)
		SET @IdWebsite_Status = 0

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	---Temp Result Table
	CREATE TABLE #TempLeadStatus (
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
		,[TOTAL_Total] INT
		)

	INSERT INTO #TempLeadStatus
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
		,[TOTAL_New] = SUM(CASE a.IdLeadStatus
				WHEN 10
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Engaged] = SUM(CASE a.IdLeadStatus
				WHEN 20
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Contacted] = SUM(CASE a.IdLeadStatus
				WHEN 21
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Hot] = SUM(CASE a.IdLeadStatus
				WHEN 30
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Warm] = SUM(CASE a.IdLeadStatus
				WHEN 40
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Cold] = SUM(CASE a.IdLeadStatus
				WHEN 50
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Closed] = SUM(CASE a.IdLeadStatus
				WHEN 60
					THEN 1
				ELSE 0
				END)
		,[TOTAL_New - Verified] = SUM(CASE a.IdLeadStatus
				WHEN 80
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Dead] = SUM(CASE a.IdLeadStatus
				WHEN 90
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Deleted] = SUM(CASE a.IdLeadStatus
				WHEN 200
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Assigned] = SUM(CASE a.IdLeadStatus
				WHEN 300
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Assigned - Not Listed] = SUM(CASE a.IdLeadStatus
				WHEN 310
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Listed] = SUM(CASE a.IdLeadStatus
				WHEN 320
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Under Contract] = SUM(CASE a.IdLeadStatus
				WHEN 330
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Released] = SUM(CASE a.IdLeadStatus
				WHEN 340
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Bad] = SUM(CASE a.IdLeadStatus
				WHEN 400
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Nuture] = SUM(CASE a.IdLeadStatus
				WHEN 410
					THEN 1
				ELSE 0
				END)
		,[TOTAL_Lost] = SUM(CASE a.IdLeadStatus
				WHEN 420
					THEN 1
				ELSE 0
				END)
		,[TOTAL_WOA] = SUM(CASE a.IdLeadStatus
				WHEN 500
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
		AND a.IdLeadStatus NOT IN (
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
		IdLeadStatus INT
		,Name VARCHAR(200)
		,[Key] VARCHAR(200)
		)

	INSERT INTO #TempStatus
	SELECT IdLeadStatus
		,[Name]
		,[Key]
	FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
	WHERE IdWebSite = @IdWebsite_Status

	ALTER TABLE #TempStatus ADD Updated_Name VARCHAR(200)

	UPDATE #TempStatus
	SET Updated_Name = 'TOTAL_' + name

	---Temp Table to get all the Lead Status
	CREATE TABLE #TempAvailableStatus (Updated_Status VARCHAR(200))

	INSERT INTO #TempAvailableStatus
	SELECT DISTINCT 'TOTAL_' + NAME
	FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
	WHERE IdLeadStatus IN (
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
	SET @SQL = 'alter table #TempLeadStatus drop column ' + @Columnname

	EXEC sp_executesql @SQL

	---To display the report
	SELECT *
	FROM #TempLeadStatus
	ORDER BY [TOTAL_Total] DESC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetLeadStatusSummary
	TO [crm]