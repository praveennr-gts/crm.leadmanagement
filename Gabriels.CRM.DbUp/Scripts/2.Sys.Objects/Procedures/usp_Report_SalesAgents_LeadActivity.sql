SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_SalesAgents_LeadActivity] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
	,@LeadActivityType INT = NULL
AS
BEGIN
	IF (
			@StartDate IS NULL
			OR @EndDate IS NULL
			)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END

	DECLARE @AgentFlag BIT = 0
		,@LoginIdAgent VARCHAR(300)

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
	BEGIN
		SET @AgentFlag = 1
	END

	DECLARE @ReportData AS TABLE (
		IdLead INT
		,CompanyName VARCHAR(500)
		,AgentName VARCHAR(500)
		,LastActive VARCHAR(200)
		,[Call] INT
		,LastCallDate VARCHAR(200)
		,Email INT
		,LastEmailDate VARCHAR(200)
		,Presentation INT
		,LastPresentationDate VARCHAR(200)
		,ProposalDate VARCHAR(200)
		,AgreementsDate VARCHAR(200)
		,Updated INT
		,LastUpdatedDate VARCHAR(200)
		,TotalActivity INT
		,TotalActivityLogged INT
		)

	INSERT INTO @ReportData (
		IdLead
		,CompanyName
		,AgentName
		)
	SELECT DISTINCT B.IdLead
		,ISNULL(A.FirstName, '') + ' ' + ISNULL(A.LastName, '') AS ClientName
		,ISNULL(D.FirstName, '') + ' ' + ISNULL(D.LastName, '') AS AgentName
	FROM Contact A WITH (NOLOCK)
	INNER JOIN Lead B WITH (NOLOCK) ON A.IdContact = B.IdContact
	INNER JOIN ContactTypes C WITH (NOLOCK) ON A.IdContact = C.IdContact
	LEFT JOIN vw_AppUser_AppUserContexts D ON A.IdAgent = D.IdAgent
	WHERE CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate
		AND A.IdAccountGroup = @IdAccountGroup
		AND A.IdAccount = @IdAccount
		AND A.Active = 1
		AND C.IdContactType = 17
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

	DECLARE @LeadActivities AS TABLE (
		IdLead INT
		,ActivityType INT
		,IdLeadActivity INT
		,DateCreated DATETIME
		,Comments VARCHAR(MAX)
		)

	INSERT INTO @LeadActivities (
		IdLead
		,ActivityType
		,IdLeadActivity
		,DateCreated
		,Comments
		)
	SELECT A.IdLead
		,B.ActivityType
		,B.IdLeadActivity
		,B.DateCreated
		,B.Comments
	FROM @ReportData A
	INNER JOIN LeadActivity B WITH (NOLOCK) ON A.IdLead = B.IdLead
	WHERE (
			ISNULL(@LeadActivityType, '') = ''
			OR (
				ISNULL(@LeadActivityType, '') <> ''
				AND B.ActivityType = @LeadActivityType
				)
			)

	DECLARE @LastActivities AS TABLE (
		IdLead INT
		,IdLeadActivity INT
		)

	INSERT INTO @LastActivities (
		IdLead
		,IdLeadActivity
		)
	SELECT Idlead
		,MAX(IdLeadActivity)
	FROM @LeadActivities
	GROUP BY IdLead

	UPDATE A
	SET A.LastActive = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	INNER JOIN @LastActivities C ON B.IdLeadActivity = c.IdLeadActivity

	UPDATE A
	SET A.ProposalDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 3015

	UPDATE A
	SET A.AgreementsDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 3019

	DECLARE @TotalCall AS TABLE (
		IdLead INT
		,Total INT
		)

	INSERT INTO @TotalCall (
		IdLead
		,Total
		)
	SELECT IdLead
		,COUNT(*) AS Total
	FROM @LeadActivities
	WHERE ActivityType = 3004
	GROUP BY Idlead

	DECLARE @TotalEmail AS TABLE (
		IdLead INT
		,Total INT
		)

	INSERT INTO @TotalEmail (
		IdLead
		,Total
		)
	SELECT IdLead
		,COUNT(*) AS Total
	FROM @LeadActivities
	WHERE ActivityType = 3000
	GROUP BY Idlead

	DECLARE @TotalPresentation AS TABLE (
		IdLead INT
		,Total INT
		)

	INSERT INTO @TotalPresentation (
		IdLead
		,Total
		)
	SELECT IdLead
		,COUNT(*) AS Total
	FROM @LeadActivities
	WHERE ActivityType = 3008
	GROUP BY Idlead

	DECLARE @TotalUpdated AS TABLE (
		IdLead INT
		,Total INT
		)

	INSERT INTO @TotalUpdated (
		IdLead
		,Total
		)
	SELECT IdLead
		,COUNT(*) AS Total
	FROM @LeadActivities
	WHERE ActivityType = 1010
	GROUP BY Idlead

	DECLARE @TotalActivity AS TABLE (
		IdLead INT
		,Total INT
		)

	INSERT INTO @TotalActivity (
		IdLead
		,Total
		)
	SELECT IdLead
		,COUNT(*) AS Total
	FROM @LeadActivities
	GROUP BY Idlead

	DECLARE @TotalActivityLogged AS TABLE (
		IdLead INT
		,Total INT
		)

	INSERT INTO @TotalActivityLogged (
		IdLead
		,Total
		)
	SELECT IdLead
		,COUNT(*) AS Total
	FROM @LeadActivities
	WHERE ActivityType NOT IN (
			1
			,30
			,40
			,1010
			)
	GROUP BY Idlead

	UPDATE A
	SET A.[Call] = B.Total
	FROM @ReportData A
	INNER JOIN @TotalCall B ON A.IdLead = B.IdLead

	UPDATE A
	SET A.[Email] = B.Total
	FROM @ReportData A
	INNER JOIN @TotalEmail B ON A.IdLead = B.IdLead

	UPDATE A
	SET A.[Presentation] = B.Total
	FROM @ReportData A
	INNER JOIN @TotalPresentation B ON A.IdLead = B.IdLead

	UPDATE A
	SET A.[Updated] = B.Total
	FROM @ReportData A
	INNER JOIN @TotalUpdated B ON A.IdLead = B.IdLead

	UPDATE A
	SET A.[TotalActivity] = B.Total
	FROM @ReportData A
	INNER JOIN @TotalActivity B ON A.IdLead = B.IdLead

	UPDATE A
	SET A.[TotalActivityLogged] = B.Total
	FROM @ReportData A
	INNER JOIN @TotalActivityLogged B ON A.IdLead = B.IdLead

	DECLARE @LastEmailActivities AS TABLE (
		IdLead INT
		,IdLeadActivity INT
		)

	INSERT INTO @LastEmailActivities (
		IdLead
		,IdLeadActivity
		)
	SELECT Idlead
		,MAX(IdLeadActivity)
	FROM @LeadActivities
	WHERE ActivityType = 3000
	GROUP BY IdLead

	DECLARE @LastCallActivities AS TABLE (
		IdLead INT
		,IdLeadActivity INT
		)

	INSERT INTO @LastCallActivities (
		IdLead
		,IdLeadActivity
		)
	SELECT Idlead
		,MAX(IdLeadActivity)
	FROM @LeadActivities
	WHERE ActivityType = 3004
	GROUP BY IdLead

	DECLARE @LastPresentationActivities AS TABLE (
		IdLead INT
		,IdLeadActivity INT
		)

	INSERT INTO @LastPresentationActivities (
		IdLead
		,IdLeadActivity
		)
	SELECT Idlead
		,MAX(IdLeadActivity)
	FROM @LeadActivities
	WHERE ActivityType = 3008
	GROUP BY IdLead

	DECLARE @LastUpdatedActivities AS TABLE (
		IdLead INT
		,IdLeadActivity INT
		)

	INSERT INTO @LastUpdatedActivities (
		IdLead
		,IdLeadActivity
		)
	SELECT Idlead
		,MAX(IdLeadActivity)
	FROM @LeadActivities
	WHERE ActivityType IN (
			1
			,30
			,40
			,1010
			)
	GROUP BY IdLead

	UPDATE A
	SET A.LastEmailDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	INNER JOIN @LastEmailActivities C ON B.IdLeadActivity = c.IdLeadActivity

	UPDATE A
	SET A.LastCallDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	INNER JOIN @LastCallActivities C ON B.IdLeadActivity = c.IdLeadActivity

	UPDATE A
	SET A.LastPresentationDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	INNER JOIN @LastPresentationActivities C ON B.IdLeadActivity = c.IdLeadActivity

	UPDATE A
	SET A.LastUpdatedDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	INNER JOIN @LastUpdatedActivities C ON B.IdLeadActivity = c.IdLeadActivity

	DECLARE @SalesAgents AS TABLE (
		Id INT IDENTITY
		,AgentName VARCHAR(300)
		)

	INSERT INTO @SalesAgents (AgentName)
	SELECT DISTINCT AgentName
	FROM @ReportData

	DECLARE @FinalReportData AS TABLE (
		CompanyName VARCHAR(500)
		,LastActive VARCHAR(200)
		,[Call] VARCHAR(200)
		,Email VARCHAR(200)
		,Presentation VARCHAR(200)
		,Proposal VARCHAR(200)
		,Agreements VARCHAR(200)
		,Updated VARCHAR(100)
		,TotalActivity VARCHAR(100)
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

		INSERT INTO @FinalReportData (CompanyName)
		SELECT '<b>' + @SaleAgentName + '</b>'

		DECLARE @FilterReportData AS TABLE (
			IdNo INT IDENTITY
			,IdLead INT
			,CompanyName VARCHAR(500)
			,AgentName VARCHAR(500)
			,LastActive VARCHAR(200)
			,[Call] VARCHAR(200)
			,LastCallDate VARCHAR(200)
			,Email VARCHAR(200)
			,LastEmailDate VARCHAR(200)
			,Presentation VARCHAR(200)
			,LastPresentationDate VARCHAR(200)
			,ProposalDate VARCHAR(200)
			,AgreementsDate VARCHAR(200)
			,Updated VARCHAR(200)
			,LastUpdatedDate VARCHAR(200)
			,TotalActivity VARCHAR(200)
			,TotalActivityLogged VARCHAR(200)
			)

		DELETE
		FROM @FilterReportData

		INSERT INTO @FilterReportData (
			IdLead
			,CompanyName
			,AgentName
			,LastActive
			,[Call]
			,LastCallDate
			,Email
			,LastEmailDate
			,Presentation
			,LastPresentationDate
			,ProposalDate
			,AgreementsDate
			,Updated
			,LastUpdatedDate
			,TotalActivity
			,TotalActivityLogged
			)
		SELECT IdLead
			,CompanyName
			,AgentName
			,LastActive
			,CAST([Call] AS VARCHAR)
			,LastCallDate
			,CAST(Email AS VARCHAR)
			,LastEmailDate
			,CAST(Presentation AS VARCHAR)
			,LastPresentationDate
			,ProposalDate
			,AgreementsDate
			,CAST(Updated AS VARCHAR)
			,LastUpdatedDate
			,CAST(TotalActivity AS VARCHAR)
			,CAST(TotalActivityLogged AS VARCHAR)
		FROM @ReportData
		WHERE AgentName = @SaleAgentName

		DECLARE @MinIdNO INT = 1
			,@MaxIdNO INT

		SET @MaxIdNO = (
				SELECT MAX(IdNo)
				FROM @FilterReportData
				)

		WHILE (@MinIdNO <= @MaxIdNO)
		BEGIN
			INSERT INTO @FinalReportData (
				CompanyName
				,LastActive
				,[Call]
				,Email
				,Presentation
				,Proposal
				,Agreements
				,Updated
				,TotalActivity
				)
			SELECT CompanyName
				,''
				,[Call]
				,Email
				,Presentation
				,''
				,''
				,Updated
				,TotalActivity
			FROM @FilterReportData
			WHERE IdNo = @MinIdNo

			INSERT INTO @FinalReportData (
				CompanyName
				,LastActive
				,[Call]
				,Email
				,Presentation
				,Proposal
				,Agreements
				,Updated
				,TotalActivity
				)
			SELECT ''
				,LastActive
				,LastCallDate
				,LastEmailDate
				,LastPresentationDate
				,ProposalDate
				,AgreementsDate
				,Updated
				,TotalActivityLogged
			FROM @FilterReportData
			WHERE IdNo = @MinIdNo

			SET @MinIdNo = @MinIdNo + 1
		END

		INSERT INTO @FinalReportData (
			CompanyName
			,LastActive
			,[Call]
			,Email
			,Presentation
			,Proposal
			,Agreements
			,Updated
			,TotalActivity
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

		SET @MinId = @MinId + 1
	END

	SELECT '<center>' + CompanyName + '</center>' AS [Company Name]
		,'<center>' + LastActive + '</center>' AS [Last Active]
		,'<center>' + [Call] + '</center>' AS [Call]
		,'<center>' + Email + '</center>' AS Email
		,'<center>' + Presentation + '</center>' AS [Presentation]
		,'<center>' + Proposal + '</center>' AS [Proposal]
		,'<center>' + Agreements + '</center>' AS [Agreements]
		,'<center>' + Updated + '</center>' AS [Updated]
		,'<center>' + TotalActivity + '</center>' AS [Total Activity]
	FROM @FinalReportData
END
GO

GRANT EXEC
	ON [dbo].usp_Report_SalesAgents_LeadActivity
	TO [crm]