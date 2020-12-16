SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_SalesAgents_LeadActivity] --434,435,'',NULL
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@IdAgent NVARCHARTVP READONLY
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	--SET @StartDate = (SELECT CONVERT(VARCHAR(10),DATEADD(month, DATEDIFF(month, 0, GETDATE()), 0),121))
	--SET @EndDate = (SELECT CONVERT(VARCHAR(10),DATEADD(d, -1, DATEADD(m, DATEDIFF(m, 0, GETDATE()) + 1, 0)),121)) 
	CREATE TABLE #Finaltable (
		[SalesAgent] VARCHAR(500)
		,[Lead Type] VARCHAR(500)
		,[Platform] VARCHAR(100)
		,[Presentation Scheduled] VARCHAR(100)
		,[Presentation Scheduled Date] DATE
		,[Presentation Delivered] VARCHAR(100)
		,[Presentation Delivered Date] DATE
		,[Proposal Delivered] VARCHAR(100)
		,[Proposal Delivered Date] DATE
		,[Agreements Delivered] VARCHAR(100)
		,[Agreements Delivered Date] DATE
		)

	CREATE TABLE #Activity (
		ActivityType INT
		,[Description] VARCHAR(50)
		)

	INSERT INTO #Activity
	SELECT ActivityType
		,[Description]
	FROM ActivityType
	WHERE [Description] LIKE '%Presentation Scheduled%'
		OR [Description] LIKE '%Presentation Delivered%'
		OR [Description] LIKE '%Proposal Delivered%'
		OR [Description] LIKE '%Agreements Sent%'

	SELECT *
	INTO #TEMP
	FROM (
		SELECT C.FirstName + ' ' + C.LastName AS ClientName
			,d.Name AS LeadType
			,a.DateCreated
			,e.[Description] AS ActivityType
			,CASE 
				WHEN b.LeadFlag = 'Xcelerate CRM'
					THEN 'Xcelerate'
				WHEN b.LeadFlag = 'Affinity Platform'
					THEN 'Affinity'
				ELSE 'Both'
				END AS LeadFlag
			,f.AgentNameFirst + ' ' + f.AgentNameLast AS AgentName
			,C.IdAgent
		FROM LeadActivity a WITH (NOLOCK)
		INNER JOIN Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		INNER JOIN Contact C WITH (NOLOCK) ON b.IdContact = c.IdContact
		LEFT JOIN LeadType d WITH (NOLOCK) ON b.IdLeadType = d.IdLeadType
		INNER JOIN #Activity e ON a.ActivityType = e.ActivityType
		LEFT JOIN Cache_Agent f WITH (NOLOCK) ON C.IdAgent = f.IdAgent
		LEFT JOIN @IdAgent T ON T.Value = C.IdAgent
		WHERE --e.ActivityType IN(100,115,200,401,410,411,412)
			--e.ActivityType IN(100,105,418,419,420,115,410,411,412,200,421,422,401,402,403)
			--AND ISNULL(b.leadflag,'')<>'' AND
			C.Active = 1
			AND C.IdAgent IN (
				SELECT IdAgent
				FROM TeamAgentAssociation
				WHERE IdTeam = 1
				)
			AND (
				@AgentFlag = 0
				OR T.Value IS NOT NULL
				)
			AND CONVERT(VARCHAR(10), a.DateCreated, 121) >= CONVERT(VARCHAR(10), @StartDate, 121)
			AND CONVERT(VARCHAR(10), a.DateCreated, 121) <= CONVERT(VARCHAR(10), @EndDate, 121)
		) dd

	CREATE TABLE #SalesAgent (
		Id INT Identity
		,IdAgent VARCHAR(50)
		)

	INSERT INTO #SalesAgent (IdAgent)
	SELECT IdAgent
	FROM TeamAgentAssociation TA
	LEFT JOIN @IdAgent T ON T.Value = TA.IdAgent
	WHERE IdTeam = 1
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)

	CREATE TABLE #AgentClientdetails (
		Id INT Identity
		,ClientName VARCHAR(500)
		,LeadType VARCHAR(100)
		,DateCreated DATE
		,ActivityType VARCHAR(300)
		,LeadFlag VARCHAR(100)
		,AgentName VARCHAR(500)
		,IdAgent VARCHAR(50)
		)

	CREATE TABLE #TotalClient (
		Id INT Identity
		,Name VARCHAR(300)
		)

	DECLARE @MinId INT
		,@MaxId INT
		,@ClientName VARCHAR(300)
		,@PresentationScheduled DATE
		,@PresentationDelivered DATE
		,@ProposalDelivered DATE
		,@Agreements DATE
		,@Leadtype VARCHAR(100)
		,@PresentationDelivered_Leadtype VARCHAR(100)
		,@ProposalDelivered_Leadtype VARCHAR(100)
		,@Agreements_Leadtype VARCHAR(100)
		,@Platform VARCHAR(100)
		,@PresentationDelivered_Platform VARCHAR(100)
		,@ProposalDelivered_Platform VARCHAR(100)
		,@Agreements_Platform VARCHAR(100)
		,@SalesIdAgent VARCHAR(50)
		,@AgentName VARCHAR(100)

	SET @MinId = 1
	SET @MaxId = (
			SELECT MAX(Id)
			FROM #SalesAgent
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @SalesIdAgent = (
				SELECT IdAgent
				FROM #SalesAgent
				WHERE Id = @MinId
				)

		INSERT INTO #AgentClientdetails (
			ClientName
			,LeadType
			,DateCreated
			,ActivityType
			,LeadFlag
			,AgentName
			,IdAgent
			)
		SELECT ClientName
			,LeadType
			,DateCreated
			,ActivityType
			,LeadFlag
			,AgentName
			,IdAgent
		FROM #TEMP
		WHERE IdAgent = ISNULL(@SalesIdAgent, IdAgent)
		ORDER BY ClientName

		INSERT INTO #TotalClient (Name)
		SELECT DISTINCT ClientName
		FROM #AgentClientdetails
		ORDER BY ClientName

		SET @AgentName = (
				SELECT TOP 1 AgentName
				FROM #AgentClientdetails
				)

		IF (ISNULL(@AgentName, '') <> '')
		BEGIN
			INSERT INTO #Finaltable (SalesAgent)
			SELECT '<div style="font-weight:bold;" > ' + @AgentName + ' </div>'
		END

		DECLARE @MinId1 INT
			,@MaxId1 INT

		SET @MinId1 = 1
		SET @MaxId1 = (
				SELECT MAX(Id)
				FROM #TotalClient
				)

		WHILE (@MinId1 <= @MaxId1)
		BEGIN
			SET @ClientName = (
					SELECT Name
					FROM #TotalClient
					WHERE Id = @MinId1
					)
			SET @PresentationScheduled = (
					SELECT MAX(DateCreated)
					FROM #AgentClientdetails
					WHERE ClientName = @ClientName
						AND ActivityType LIKE '%Presentation Scheduled%'
					)
			SET @PresentationDelivered = (
					SELECT MAX(DateCreated)
					FROM #AgentClientdetails
					WHERE ClientName = @ClientName
						AND ActivityType LIKE '%Presentation Delivered%'
						AND CONVERT(VARCHAR(10), DateCreated, 101) > @PresentationScheduled
					)
			SET @ProposalDelivered = (
					SELECT MAX(DateCreated)
					FROM #AgentClientdetails
					WHERE ClientName = @ClientName
						AND ActivityType LIKE '%Proposal Delivered%'
						AND CONVERT(VARCHAR(10), DateCreated, 101) > @PresentationScheduled
					)
			SET @Agreements = (
					SELECT MAX(DateCreated)
					FROM #AgentClientdetails
					WHERE ClientName = @ClientName
						AND ActivityType LIKE '%Agreements Sent%'
						AND CONVERT(VARCHAR(10), DateCreated, 101) > @PresentationScheduled
					)
			SET @Leadtype = (
					SELECT TOP 1 LeadType
					FROM #AgentClientdetails
					WHERE ClientName = @ClientName
						AND ISNULL(LeadType, '') <> ''
					)
			SET @Platform = (
					SELECT TOP 1 LeadFlag
					FROM #AgentClientdetails
					WHERE ClientName = @ClientName
						AND CONVERT(VARCHAR(10), DateCreated, 101) = @PresentationScheduled
					)

			IF (
					ISNULL(@Leadtype, '') <> ''
					AND ISNULL(@ClientName, '') <> ''
					)
			BEGIN
				INSERT INTO #Finaltable (
					[SalesAgent]
					,[Lead Type]
					,[Platform]
					,[Presentation Scheduled]
					,[Presentation Scheduled Date]
					,[Presentation Delivered]
					,[Presentation Delivered Date]
					,[Proposal Delivered]
					,[Proposal Delivered Date]
					,[Agreements Delivered]
					,[Agreements Delivered Date]
					)
				SELECT @ClientName
					,@Leadtype
					,@Platform
					,CASE 
						WHEN ISNULL(@PresentationScheduled, '') <> ''
							THEN 'X'
						ELSE ''
						END
					,@PresentationScheduled
					,CASE 
						WHEN ISNULL(@PresentationDelivered, '') <> ''
							THEN 'X'
						ELSE ''
						END
					,@PresentationDelivered
					,CASE 
						WHEN ISNULL(@ProposalDelivered, '') <> ''
							THEN 'X'
						ELSE ''
						END
					,@ProposalDelivered
					,CASE 
						WHEN ISNULL(@Agreements, '') <> ''
							THEN 'X'
						ELSE ''
						END
					,@Agreements
			END

			SET @MinId1 = @MinId1 + 1
		END

		TRUNCATE TABLE #AgentClientdetails

		TRUNCATE TABLE #TotalClient

		IF (ISNULL(@AgentName, '') <> '')
			INSERT INTO #Finaltable (
				[SalesAgent]
				,[Lead Type]
				,[Platform]
				,[Presentation Scheduled]
				,[Presentation Scheduled Date]
				,[Presentation Delivered]
				,[Presentation Delivered Date]
				,[Proposal Delivered]
				,[Proposal Delivered Date]
				,[Agreements Delivered]
				,[Agreements Delivered Date]
				)
			SELECT ''
				,''
				,''
				,''
				,''
				,''
				,''
				,''
				,''
				,''
				,''

		SET @MinId = @MinId + 1
	END

	--UPDATE #Finaltable SET 
	--	[Presentation Scheduled Date] = REPLACE([Presentation Scheduled Date],'1900-01-01',''),
	--	[Presentation Delivered Date] = REPLACE([Presentation Delivered Date],'1900-01-01',''),
	--	[Proposal Delivered Date] = REPLACE([Proposal Delivered Date],'1900-01-01',''),
	--	[Agreements Delivered Date] = REPLACE([Agreements Delivered Date],'1900-01-01','')
	SELECT ISNULL(('<div style="text-align: center" > ' + [SalesAgent] + ' </div>'), '') '   '
		,ISNULL(('<div style="text-align: center" > ' + [Lead Type] + ' </div>'), '') [Lead Type]
		,ISNULL(('<div style="text-align: center" > ' + [Platform] + ' </div>'), '') [Platform]
		,ISNULL(('<div style="text-align: center" > ' + [Presentation Scheduled] + ' </div>'), '') [Presentation Scheduled]
		,('<div style="text-align: center" > ' + REPLACE(REPLACE(CONVERT(VARCHAR(10), [Presentation Scheduled Date], 101), '1900-01-01', ''), '01/01/1900', '') + ' </div>') [Presentation Scheduled Date]
		,-- [Presentation Scheduled Date],
		--REPLACE(CONVERT(VARCHAR(10),('<div style="text-align: center" > '+ [Presentation Scheduled Date] +' </div>'),101),'1900-01-01','') [Presentation Scheduled Date],
		ISNULL(('<div style="text-align: center" > ' + [Presentation Delivered] + ' </div>'), '') [Presentation Delivered]
		,('<div style="text-align: center" > ' + REPLACE(REPLACE(CONVERT(VARCHAR(10), [Presentation Delivered Date], 101), '1900-01-01', ''), '01/01/1900', '') + ' </div>') [Presentation Delivered Date]
		,ISNULL(('<div style="text-align: center" > ' + [Proposal Delivered] + ' </div>'), '') [Proposal Delivered]
		,('<div style="text-align: center" > ' + REPLACE(REPLACE(CONVERT(VARCHAR(10), [Proposal Delivered Date], 101), '1900-01-01', ''), '01/01/1900', '') + ' </div>') [Proposal Delivered Date]
		,ISNULL(('<div style="text-align: center" > ' + [Agreements Delivered] + ' </div>'), '') [Agreements Delivered]
		,('<div style="text-align: center" > ' + REPLACE(REPLACE(CONVERT(VARCHAR(10), [Agreements Delivered Date], 101), '1900-01-01', ''), '01/01/1900', '') + ' </div>') [Agreements Delivered Date]
	FROM #Finaltable
END
GO

GRANT EXEC
	ON usp_Report_SalesAgents_LeadActivity
	TO CRM