SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetCSMAgentActivity_DailySummary_v2] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
	,@CustomerActivityType INT = NULL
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
		,Meeting INT
		,LastMeetingDate VARCHAR(200)
		,BetaDeliveredDate VARCHAR(200)
		,LaunchDate VARCHAR(200)
		,Updated INT
		,LastUpdatedDate VARCHAR(200)
		,LostDate VARCHAR(200)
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
		AND C.IdContactType = 12
		AND A.IdAgent IN (
			SELECT IdAgent
			FROM TeamAgentAssociation A
			LEFT JOIN @IdAgent B ON A.IdAgent = B.[Value]
			WHERE IdTeam = 3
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
			ISNULL(@CustomerActivityType, '') = ''
			OR (
				ISNULL(@CustomerActivityType, '') <> ''
				AND B.ActivityType = @CustomerActivityType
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
	SET A.BetaDeliveredDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 3035

	UPDATE A
	SET A.LaunchDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 3036

	UPDATE A
	SET A.LostDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 40
		AND B.Comments = 'Lost'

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

	DECLARE @TotalMeeting AS TABLE (
		IdLead INT
		,Total INT
		)

	INSERT INTO @TotalMeeting (
		IdLead
		,Total
		)
	SELECT IdLead
		,COUNT(*) AS Total
	FROM @LeadActivities
	WHERE ActivityType = 3071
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
	SET A.[Meeting] = B.Total
	FROM @ReportData A
	INNER JOIN @TotalMeeting B ON A.IdLead = B.IdLead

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

	DECLARE @LastMeetingActivities AS TABLE (
		IdLead INT
		,IdLeadActivity INT
		)

	INSERT INTO @LastMeetingActivities (
		IdLead
		,IdLeadActivity
		)
	SELECT Idlead
		,MAX(IdLeadActivity)
	FROM @LeadActivities
	WHERE ActivityType = 3071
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
	SET A.LastMeetingDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	INNER JOIN @LastMeetingActivities C ON B.IdLeadActivity = c.IdLeadActivity

	UPDATE A
	SET A.LastUpdatedDate = CAST(B.DateCreated AS VARCHAR)
	FROM @ReportData A
	INNER JOIN @LeadActivities B ON A.IdLead = B.IdLead
	INNER JOIN @LastUpdatedActivities C ON B.IdLeadActivity = c.IdLeadActivity

	DECLARE @CSMAgents AS TABLE (
		Id INT IDENTITY
		,AgentName VARCHAR(300)
		)

	INSERT INTO @CSMAgents (AgentName)
	SELECT DISTINCT AgentName
	FROM @ReportData

	DECLARE @FinalReportData AS TABLE (
		CompanyName VARCHAR(500)
		,LastActive VARCHAR(200)
		,[Call] VARCHAR(200)
		,Email VARCHAR(200)
		,Meeting VARCHAR(200)
		,BetaDelivered VARCHAR(200)
		,Launch VARCHAR(200)
		,Updated VARCHAR(100)
		,Lost VARCHAR(200)
		,TotalActivity VARCHAR(100)
		)
	DECLARE @MinId INT = 1
		,@MaxId INT
		,@CSMAgentName VARCHAR(300)

	SET @MaxId = (
			SELECT MAX(Id)
			FROM @CSMAgents
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @CSMAgentName = (
				SELECT AgentName
				FROM @CSMAgents
				WHERE Id = @MinId
				)

		INSERT INTO @FinalReportData (CompanyName)
		SELECT '<b>' + @CSMAgentName + '</b>'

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
			,Meeting VARCHAR(200)
			,LastMeetingDate VARCHAR(200)
			,BetaDeliveredDate VARCHAR(200)
			,LaunchDate VARCHAR(200)
			,Updated VARCHAR(200)
			,LastUpdatedDate VARCHAR(200)
			,LostDate VARCHAR(200)
			,TotalActivity VARCHAR(200)
			,TotalActivityLogged VARCHAR(200)
			)
			
		DELETE FROM @FilterReportData

		INSERT INTO @FilterReportData (
			IdLead
			,CompanyName
			,AgentName
			,LastActive
			,[Call]
			,LastCallDate
			,Email
			,LastEmailDate
			,Meeting
			,LastMeetingDate
			,BetaDeliveredDate
			,LaunchDate
			,Updated
			,LastUpdatedDate
			,LostDate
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
			,CAST(Meeting AS VARCHAR)
			,LastMeetingDate
			,BetaDeliveredDate
			,LaunchDate
			,CAST(Updated AS VARCHAR)
			,LastUpdatedDate
			,LostDate
			,CAST(TotalActivity AS VARCHAR)
			,CAST(TotalActivityLogged AS VARCHAR)
		FROM @ReportData
		WHERE AgentName = @CSMAgentName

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
				,Meeting
				,BetaDelivered
				,Launch
				,Updated
				,Lost
				,TotalActivity
				)
			SELECT CompanyName
				,''
				,[Call]
				,Email
				,Meeting
				,''
				,''
				,Updated
				,''
				,TotalActivity
			FROM @FilterReportData
			WHERE IdNo = @MinIdNo
			
			
			INSERT INTO @FinalReportData (
				CompanyName
				,LastActive
				,[Call]
				,Email
				,Meeting
				,BetaDelivered
				,Launch
				,Updated
				,Lost
				,TotalActivity
				)
			SELECT ''
				,LastActive
				,LastCallDate
				,LastEmailDate
				,LastMeetingDate
				,BetaDeliveredDate
				,LaunchDate
				,Updated
				,LostDate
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
			,Meeting
			,BetaDelivered
			,Launch
			,Updated
			,Lost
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
		,'<center>' + LastActive + '</center>' AS [Last Active]
		,'<center>' + [Call] + '</center>' AS [Call]
		,'<center>' + Email + '</center>' AS Email
		,'<center>' + Meeting + '</center>' AS [Meeting]
		,'<center>' + BetaDelivered + '</center>' AS [Beta Delivered]
		,'<center>' + Launch + '</center>' AS [Launch]
		,'<center>' + Updated + '</center>' AS [Updated]
		,'<center>' + Lost + '</center>' AS [Lost]
		,'<center>' + TotalActivity + '</center>' AS [Total Activity]
	FROM @FinalReportData
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetCSMAgentActivity_DailySummary_v2
	TO [crm]