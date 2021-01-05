SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetLeadDistribution] -- 10,874,'','7-1-2016','7-29-2016'
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent VARCHAR(50) = NULL
AS
BEGIN
	DECLARE @WebsiteName VARCHAR(100)
		,@IdWebsite INT

	IF OBJECT_ID('tempdb.dbo.##AgentTempLeadActivity', 'U') IS NOT NULL
		 DROP TABLE ##AgentTempLeadActivity; 

	--------------------------------------------------------------------------------------
	-- Get Primary Account & Website
	--------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @WebsiteName = b.WebsiteName
		,@IdWebsite = b.IdWebSite
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN vw_Admin_Website b WITH (NOLOCK) ON a.IdWebsite = b.IdWebSite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	CREATE TABLE #LeadActivity (
		Idno INT IDENTITY(1, 1)
		,IdLeadType INT
		,Name VARCHAR(100)
		)

	INSERT INTO #LeadActivity
	SELECT DISTINCT b.IdLeadType
		,CASE 
			WHEN c.Name = 'Web'
				THEN 'TOTAL_' + @WebsiteName
			ELSE 'TOTAL_' + c.Name
			END
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.LeadType c WITH (NOLOCK) ON b.IdLeadType = c.IdLeadType
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND a.Active = 1
		AND a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
	ORDER BY b.IdLeadType

	DECLARE @SqlQuery NVARCHAR(MAX)
		,@SqlSelect NVARCHAR(MAX)
		,@Min INT
		,@Max INT
		,@CurrentIdLeadType INT
		,@CurrentName VARCHAR(100)

	SELECT @Min = MIN(Idno)
		,@Max = MAX(Idno)
	FROM #LeadActivity

	SET @SqlQuery = 'CREATE TABLE ##AgentTempLeadActivity (IdAgent VARCHAR(50),AgentName VARCHAR(100)'

	WHILE @Min <= @Max
	BEGIN
		SELECT @CurrentIdLeadType = IdLeadType
			,@CurrentName = Name
		FROM #LeadActivity
		WHERE Idno = @Min

		SET @SqlQuery = @SqlQuery + ',[' + CONVERT(NVARCHAR, @CurrentIdLeadType) + '] INT DEFAULT ' + CONVERT(VARCHAR, @CurrentIdLeadType) + ',' + '[' + @CurrentName + '] INT DEFAULT 0'
		SET @Min = @Min + 1
	END

	SET @SqlQuery = @SqlQuery + ',TOTAL_Total INT DEFAULT 0)'

	EXEC sp_executesql @SqlQuery

	INSERT INTO ##AgentTempLeadActivity (
		IdAgent
		,AgentName
		)
	SELECT DISTINCT a.IdAgent
		,d.AgentNameFirst + ' ' + d.AgentNameLast
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.LeadType c WITH (NOLOCK) ON b.IdLeadType = c.IdLeadType
	INNER JOIN dbo.Cache_Agent d WITH (NOLOCK) ON a.IdAgent = d.IdAgent
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND a.Active = 1
		AND a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
	ORDER BY d.AgentNameFirst + ' ' + d.AgentNameLast

	INSERT INTO ##AgentTempLeadActivity (
		IdAgent
		,AgentName
		)
	VALUES (
		''
		,''
		)

	CREATE TABLE #AgentLeadCount (
		IdAgent VARCHAR(50)
		,AgentName VARCHAR(100)
		,IdLeadType INT
		,LeadCount INT
		)

	INSERT INTO #AgentLeadCount
	SELECT a.IdAgent
		,d.AgentNameFirst + ' ' + d.AgentNameLast
		,b.IdLeadType
		,COUNT(*)
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.LeadType c WITH (NOLOCK) ON b.IdLeadType = c.IdLeadType
	LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK) ON a.IdAgent = d.IdAgent
		AND d.IdWebsite = @IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND a.Active = 1 ---and ISNULL(a.IdAgent,'')<>''
		AND a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
	GROUP BY a.IdAgent
		,d.AgentNameFirst + ' ' + d.AgentNameLast
		,b.IdLeadType
	ORDER BY d.AgentNameFirst + ' ' + d.AgentNameLast

	SET @SqlSelect = 'SELECT AgentName,'

	SELECT @Min = MIN(Idno)
		,@Max = MAX(Idno)
	FROM #LeadActivity

	WHILE @Min <= @Max
	BEGIN
		SELECT @CurrentIdLeadType = IdLeadType
			,@CurrentName = Name
		FROM #LeadActivity
		WHERE Idno = @Min

		SET @SqlQuery = 'UPDATE a SET a.[' + @CurrentName + ']=b.leadcount,a.[TOTAL_Total]=a.[TOTAL_Total]+b.leadcount
					FROM ##AgentTempLeadActivity a
						INNER JOIN #AgentLeadCount b
							ON a.IdAgent=b.IdAgent 
								AND a.[' + CONVERT(NVARCHAR, @CurrentIdLeadType) + ']=b.IdLeadType
					WHERE b.IdLeadType=' + CONVERT(NVARCHAR, @CurrentIdLeadType)
		SET @SqlSelect = @SqlSelect + '[' + @CurrentName + '],'

		EXEC sp_executesql @SqlQuery

		--EXEC sp_executesql @SqlDelete
		SET @Min = @Min + 1
	END

	SET @SqlSelect = @SqlSelect + 'TOTAL_Total FROM ##AgentTempLeadActivity ORDER BY AgentName'

	EXEC sp_executesql @SqlSelect

	END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetLeadDistribution
	TO [crm]