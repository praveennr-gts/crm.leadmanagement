SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_Sales_LeadStatusSummary] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@IdAgent NVARCHARTVP READONLY
	,@RangeDate INT = 0
	,@IdContactStatus IntTVP ReadOnly
AS
BEGIN
	DECLARE @StartDate DATETIME = NULL
		,@EndDate DATETIME = NULL
		,@AgentFlag BIT = 0
		,@LoginIdAgent VARCHAR(300)
		,@IdWebsite INT = 0

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @LoginIdAgent = CASE 
			WHEN RecordType = 3
				THEN NULL
			ELSE IdAgent
			END
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	IF @RangeDate <> 0
	BEGIN
		SELECT @StartDate = CASE 
				WHEN @RangeDate = 1
					THEN CAST(DATEADD(DD, - DAY(GETDATE()) + 1, GETDATE()) AS DATE)
				WHEN @RangeDate = 2
					THEN DATEADD(MM, - 1, CAST(DATEADD(DD, - DAY(GETDATE()) + 1, GETDATE()) AS DATE))
				WHEN @RangeDate = 3
					THEN DATEADD(MM, - 3, CAST(DATEADD(DD, - DAY(GETDATE()) + 1, GETDATE()) AS DATE))
				WHEN @RangeDate = 4
					THEN DATEADD(MM, - 6, CAST(DATEADD(DD, - DAY(GETDATE()) + 1, GETDATE()) AS DATE))
				WHEN @RangeDate = 5
					THEN CAST(YEAR(GETDATE()) AS VARCHAR) + '-01-01'
				END

		SELECT @EndDate = CASE 
				WHEN @RangeDate = 1
					THEN GETDATE()
				WHEN @RangeDate = 2
					THEN CAST(DATEADD(DD, - DAY(GETDATE()), GETDATE()) AS DATE)
				WHEN @RangeDate = 3
					THEN CAST(DATEADD(DD, - DAY(GETDATE()), GETDATE()) AS DATE)
				WHEN @RangeDate = 4
					THEN CAST(DATEADD(DD, - DAY(GETDATE()), GETDATE()) AS DATE)
				WHEN @RangeDate = 5
					THEN GETDATE()
				END
	END

	DECLARE @BaseData TABLE (
		AgentName VARCHAR(300)
		,[New] INT
		,Engage INT
		,Presentation INT
		,Proposal INT
		,Agreements INT
		,Closed INT
		,Lost INT
		)
	DECLARE @Base TABLE (
		AgentName VARCHAR(300)
		,ContactStatus VARCHAR(300)
		,IdContact INT
		)

	INSERT INTO @Base (
		AgentName
		,ContactStatus
		,IdContact
		)
	SELECT ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '') AS AgentName
		,B.[Name] AS ContactStatus
		,A.IdContact
	FROM Contact A WITH (NOLOCK)
	INNER JOIN Configuration_ContactStatus B WITH (NOLOCK) ON A.IdContactStatus = B.IdContactStatus
		AND B.IdWebsite = @IdWebsite
		AND B.IdContactStatus < 1000
	INNER JOIN vw_AppUser_AppUserContexts C WITH (NOLOCK) ON A.IdAgent = C.IdAgent
	WHERE A.IdAccount = @IdAccount
		AND A.IdAccountGroup = @IdAccountGroup
		AND A.Active = 1
		AND (
			(
				CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
				AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate
				)
			OR @RangeDate = 0
			)
		AND A.IdAgent IN (
			SELECT IdAgent
			FROM TeamAgentAssociation A
			LEFT JOIN @IdAgent B ON A.IdAgent = B.[Value]
			WHERE IdTeam = '1'
				AND (
					@AgentFlag = 0
					OR B.[Value] IS NOT NULL
					)
				AND (ISNULL(@LoginIdAgent, A.IdAgent) = A.IdAgent)
			)
		AND (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM @IdContactStatus
				)
			OR A.IdContactStatus IN (
				SELECT Value
				FROM @IdContactStatus
				)
			)

	SELECT *
	INTO #TempBaseData
	FROM (
		SELECT AgentName
			,ContactStatus
			,COUNT(IdContact) ContactCount
		FROM @Base
		GROUP BY AgentName
			,ContactStatus
		) Z

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM #TempBaseData
			)
	BEGIN
		SELECT '<span style=''display:block;text-align:center''>No Data Found</span>' Message

		RETURN
	END

	INSERT INTO @BaseData (AgentName)
	SELECT DISTINCT AgentName
	FROM #TempBaseData

	UPDATE BD
	SET BD.New = ISNULL(TB.ContactCount, 0)
	FROM @BaseData BD
	LEFT JOIN #TempBaseData TB ON BD.AgentName = TB.AgentName
	WHERE TB.ContactStatus = 'New'

	UPDATE BD
	SET BD.Closed = ISNULL(TB.ContactCount, 0)
	FROM @BaseData BD
	LEFT JOIN #TempBaseData TB ON BD.AgentName = TB.AgentName
	WHERE TB.ContactStatus = 'Closed'

	UPDATE BD
	SET BD.Lost = ISNULL(TB.ContactCount, 0)
	FROM @BaseData BD
	LEFT JOIN #TempBaseData TB ON BD.AgentName = TB.AgentName
	WHERE TB.ContactStatus = 'Lost'

	UPDATE BD
	SET BD.Engage = ISNULL(TB.ContactCount, 0)
	FROM @BaseData BD
	LEFT JOIN #TempBaseData TB ON BD.AgentName = TB.AgentName
	WHERE TB.ContactStatus = 'Engage'

	UPDATE BD
	SET BD.[Presentation] = ISNULL(TB.ContactCount, 0)
	FROM @BaseData BD
	LEFT JOIN #TempBaseData TB ON BD.AgentName = TB.AgentName
	WHERE TB.ContactStatus = 'Presentation'

	UPDATE BD
	SET BD.[Proposal] = ISNULL(TB.ContactCount, 0)
	FROM @BaseData BD
	LEFT JOIN #TempBaseData TB ON BD.AgentName = TB.AgentName
	WHERE TB.ContactStatus = 'Proposal'

	UPDATE BD
	SET BD.[Agreements] = ISNULL(TB.ContactCount, 0)
	FROM @BaseData BD
	LEFT JOIN #TempBaseData TB ON BD.AgentName = TB.AgentName
	WHERE TB.ContactStatus = 'Agreements'

	DECLARE @SalesAgents AS TABLE (
		Id INT IDENTITY
		,AgentName VARCHAR(300)
		)

	INSERT INTO @SalesAgents (AgentName)
	SELECT DISTINCT AgentName
	FROM @BaseData

	INSERT INTO @BaseData (
		AgentName
		,Closed
		,Agreements
		,Proposal
		,Presentation
		,[New]
		,Engage
		,Lost
		)
	SELECT 'Total'
		,SUM(Closed)
		,SUM(Agreements)
		,SUM(Proposal)
		,SUM(Presentation)
		,SUM(New)
		,SUM(Engage)
		,SUM(Lost)
	FROM @BaseData

	DECLARE @FinalReportData AS TABLE (
		Closed VARCHAR(300)
		,Agreements VARCHAR(100)
		,[Proposal] VARCHAR(100)
		,Presentation VARCHAR(100)
		,[New] VARCHAR(100)
		,Engage VARCHAR(100)
		,Lost VARCHAR(100)
		)
	DECLARE @MinId INT = 1
		,@MaxId INT
		,@SaleAgentName VARCHAR(300)

	SET @MaxId = (
			SELECT MAX(Id)
			FROM @SalesAgents
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @SaleAgentName = (
				SELECT AgentName
				FROM @SalesAgents
				WHERE Id = @MinId
				)

		INSERT INTO @FinalReportData (Closed)
		SELECT '<b>' + @SaleAgentName + '</b>'

		INSERT INTO @FinalReportData (
			Closed
			,Agreements
			,Proposal
			,Presentation
			,[New]
			,Engage
			,Lost
			)
		SELECT CAST(Closed AS VARCHAR)
			,CAST(Agreements AS VARCHAR)
			,CAST(Proposal AS VARCHAR)
			,CAST(Presentation AS VARCHAR)
			,CAST([New] AS VARCHAR)
			,CAST(Engage AS VARCHAR)
			,CAST(Lost AS VARCHAR)
		FROM @BaseData
		WHERE AgentName = @SaleAgentName

		INSERT INTO @FinalReportData (
			Closed
			,Agreements
			,Proposal
			,Presentation
			,[New]
			,Engage
			,Lost
			)
		SELECT ''
			,''
			,''
			,''
			,''
			,''
			,''

		SET @MinId = @MinId + 1
	END

	INSERT INTO @FinalReportData (
		Closed
		,Agreements
		,Proposal
		,Presentation
		,[New]
		,Engage
		,Lost
		)
	SELECT 'Total - ' + CAST(Closed AS VARCHAR)
		,'Total - ' + CAST(Agreements AS VARCHAR)
		,'Total - ' + CAST(Proposal AS VARCHAR)
		,'Total - ' + CAST(Presentation AS VARCHAR)
		,'Total - ' + CAST(New AS VARCHAR)
		,'Total - ' + CAST(Engage AS VARCHAR)
		,'Total - ' + CAST(Lost AS VARCHAR)
	FROM @BaseData
	WHERE AgentName = 'Total'

	SELECT '<center>' + Closed + '</center>' AS [Closed]
		,'<center>' + Agreements + '</center>' AS [Agreements]
		,'<center>' + Proposal + '</center>' AS [Propasal]
		,'<center>' + Presentation + '</center>' AS [Presentation]
		,'<center>' + New + '</center>' AS [New]
		,'<center>' + Engage + '</center>' AS [Engage]
		,'<center>' + Lost + '</center>' AS [Lost]
	FROM @FinalReportData
END
GO

GRANT EXEC
	ON [dbo].usp_Report_Sales_LeadStatusSummary
	TO [crm]