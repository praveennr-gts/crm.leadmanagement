SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_Lost_Lead_Summary] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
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
		,Reason VARCHAR(MAX)
		,LastActivity VARCHAR(200)
		,[Call] INT
		,Email INT
		,Presentation INT
		,Propasal VARCHAR(200)
		,Agreements VARCHAR(200)
		,Updated INT
		,TotalActivity INT
		)

	INSERT INTO @ReportData (
		IdLead
		,CompanyName
		,AgentName
		)
	SELECT DISTINCT B.IdLead
		,ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '') AS ClientName
		,ISNULL(D.FirstName, '') + ' ' + ISNULL(D.LastName, '') AS AgentName
	FROM LeadActivity A WITH (NOLOCK)
	INNER JOIN Lead B WITH (NOLOCK) ON A.IdLead = B.Idlead
	INNER JOIN Contact C WITH (NOLOCK) ON B.IdContact = C.IdContact
	LEFT JOIN vw_AppUser_AppUserContexts D ON C.IdAgent = D.IdAgent
	WHERE C.IdContactStatus = 100
		AND CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate
		AND C.IdAccountGroup = @IdAccountGroup
		AND C.IdAccount = @IdAccount
		AND C.Active = 1
		AND A.ActivityType = 40
		AND A.Comments = 'Lost'
		AND C.IdAgent IN (
			SELECT IdAgent
			FROM TeamAgentAssociation A
			LEFT JOIN @IdAgent B ON A.IdAgent = B.[Value]
			WHERE IdTeam = 1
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
		,Comments VARCHAR(MAX)
		,DateCreated DATETIME
		)

	INSERT INTO @LeadActivities (
		IdLead
		,ActivityType
		,IdLeadActivity
		,Comments
		,DateCreated
		)
	SELECT A.IdLead
		,B.ActivityType
		,B.IdLeadActivity
		,B.Comments
		,B.DateCreated
	FROM @ReportData A
	INNER JOIN LeadActivity B WITH (NOLOCK) ON A.IdLead = B.IdLead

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
	WHERE ActivityType = 40
		AND Comments = 'Lost'
	GROUP BY IdLead

	UPDATE A
	SET A.Reason = b.Comments
		,A.LastActivity = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	INNER JOIN @LastActivities C ON B.IdLeadActivity = c.IdLeadActivity

	UPDATE A
	SET A.Propasal = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 3015

	UPDATE A
	SET A.Agreements = CAST(B.DateCreated AS VARCHAR)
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

	DECLARE @SalesAgents AS TABLE (
		Id INT IDENTITY
		,AgentName VARCHAR(300)
		)

	INSERT INTO @SalesAgents (AgentName)
	SELECT DISTINCT AgentName
	FROM @ReportData

	DECLARE @FinalReportData AS TABLE (
		CompanyName VARCHAR(500)
		,Reason VARCHAR(MAX)
		,LastActivity VARCHAR(200)
		,[Call] VARCHAR(100)
		,Email VARCHAR(100)
		,Presentation VARCHAR(100)
		,Propasal VARCHAR(200)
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

		INSERT INTO @FinalReportData (
			CompanyName
			,Reason
			,LastActivity
			,[Call]
			,Email
			,Presentation
			,Propasal
			,Agreements
			,Updated
			,TotalActivity
			)
		SELECT CompanyName
			,Reason
			,LastActivity
			,CAST([Call] AS VARCHAR)
			,CAST(Email AS VARCHAR)
			,CAST(Presentation AS VARCHAR)
			,Propasal
			,Agreements
			,CAST(Updated AS VARCHAR)
			,CAST(TotalActivity AS VARCHAR)
		FROM @ReportData
		WHERE AgentName = @SaleAgentName

		INSERT INTO @FinalReportData (
			CompanyName
			,Reason
			,LastActivity
			,[Call]
			,Email
			,Presentation
			,Propasal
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
			,''

		SET @MinId = @MinId + 1
	END

	SELECT '<center>' + CompanyName + '</center>' AS [Company Name]
		,'<center>' + Reason + '</center>' AS [Reason]
		,'<center>' + LastActivity + '</center>' AS [Last Activity]
		,'<center>' + [Call] + '</center>' AS [Call]
		,'<center>' + Email + '</center>' AS Email
		,'<center>' + Presentation + '</center>' AS [Presentation]
		,'<center>' + Propasal + '</center>' AS [Proposal]
		,'<center>' + Agreements + '</center>' AS [Agreements]
		,'<center>' + Updated + '</center>' AS [Updated]
		,'<center>' + TotalActivity + '</center>' AS [Total Activity]
	FROM @FinalReportData
END
GO

GRANT EXEC
	ON [dbo].usp_Report_Lost_Lead_Summary
	TO [crm]