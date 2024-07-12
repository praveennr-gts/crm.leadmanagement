SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetCustomerLostLegal] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
	,@CustomerIdContactStatus IntTVP ReadOnly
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
		,@IdWebsite INT = 0
		,@LoginIdAgent VARCHAR(300)

	SELECT @LoginIdAgent = CASE 
			WHEN RecordType = 3
				THEN NULL
			ELSE IdAgent
			END
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
	BEGIN
		SET @AgentFlag = 1
	END

	DECLARE @ReportRepords AS TABLE (
		IdLead INT
		,CustomerName VARCHAR(500)
		,[Status] VARCHAR(200)
		,DateActive VARCHAR(300)
		,DateLost VARCHAR(300)
		,LastActivity VARCHAR(500)
		,TotalActivity VARCHAR(200)
		,ReasonLost VARCHAR(MAX)
		,CSMAgent VARCHAR(200)
		)

	INSERT INTO @ReportRepords (
		IdLead
		,CustomerName
		,[Status]
		,DateActive
		,CSMAgent
		)
	SELECT DISTINCT B.IdLead
		,ISNULL(A.FirstName, '') + ' ' + ISNULL(A.LastName, '')
		,C.[Name]
		,CAST(A.DateCreated AS VARCHAR)
		,ISNULL(D.FirstName, '') + ' ' + ISNULL(D.LastName, '')
	FROM CONTACT A WITH (NOLOCK)
	INNER JOIN LEAD B WITH (NOLOCK) ON A.IdContact = B.IdContact
	INNER JOIN ContactTypes E WITH (NOLOCK) ON A.IdContact = E.IdContact
		AND E.IdContactType = 12
	LEFT JOIN Configuration_ContactStatus C WITH (NOLOCK) ON A.IdContactStatus = C.IdContactStatus
		AND C.IdWebsite = @IdWebsite
	LEFT JOIN vw_AppUser_AppUserContexts D WITH (NOLOCK) ON A.IdAgent = D.IdAgent
		AND A.IdAccountGroup = D.IdAccountGroup
	LEFT JOIN @IdAgent T ON A.IdAgent = T.Value
	WHERE CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate
		AND A.IdAccountGroup = @IdAccountGroup
		AND A.IdAccount = @IdAccount
		AND A.Active = 1
		AND A.IdAgent = ISNULL(@LoginIdAgent, A.IdAgent)
		AND A.IdContactStatus IN (
			1100
			,1300
			,1700
			)
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM @CustomerIdContactStatus
				)
			OR A.IdContactStatus IN (
				SELECT Value
				FROM @CustomerIdContactStatus
				)
			)

	DECLARE @ActivityDetails AS TABLE (
		IdLead INT
		,LastActivity INT
		,NoOfActivities INT
		,ActivityName VARCHAR(200)
		)

	INSERT INTO @ActivityDetails (
		IdLead
		,LastActivity
		,NoOfActivities
		)
	SELECT A.IdLead
		,MAX(B.IdleadActivity)
		,COUNT(B.IdLeadActivity)
	FROM @ReportRepords A
	INNER JOIN LeadActivity B WITH (NOLOCK) ON A.IdLead = B.IdLead
	GROUP BY A.IdLead

	UPDATE A
	SET A.ActivityName = C.[Description] + '</br>' + CAST(B.DateCreated AS VARCHAR)
	FROM @ActivityDetails A
	INNER JOIN LeadActivity B WITH (NOLOCK) ON A.LastActivity = b.IdLeadActivity
	INNER JOIN Configuration_LeadActivity C WITH (NOLOCK) ON B.ActivityType = c.ActivityType
		AND IdWebsite = @IdWebsite

	UPDATE A
	SET A.LastActivity = B.ActivityName
		,A.TotalActivity = CAST(B.NoOfActivities AS VARCHAR)
	FROM @ReportRepords A
	INNER JOIN @ActivityDetails B ON A.IdLead = B.IdLead

	DECLARE @LostActivityDetails AS TABLE (
		IdLead INT
		,LastActivity INT
		)

	INSERT INTO @LostActivityDetails (
		IdLead
		,LastActivity
		)
	SELECT A.IdLead
		,MAX(B.IdleadActivity)
	FROM @ReportRepords A
	INNER JOIN LeadActivity B WITH (NOLOCK) ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 3039
	GROUP BY A.IdLead

	UPDATE A
	SET A.ReasonLost = C.Comments
	FROM @ReportRepords A
	INNER JOIN @LostActivityDetails B ON A.IdLead = B.IdLead
	INNER JOIN LeadActivity C WITH (NOLOCK) ON B.LastActivity = C.IdLeadActivity

	DECLARE @LostStatusDetails AS TABLE (
		IdLead INT
		,LastActivity INT
		)

	INSERT INTO @LostStatusDetails (
		IdLead
		,LastActivity
		)
	SELECT A.IdLead
		,MAX(B.IdleadActivity)
	FROM @ReportRepords A
	INNER JOIN LeadActivity B WITH (NOLOCK) ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 40
		AND B.Comments = 'Lost'
	GROUP BY A.IdLead

	UPDATE A
	SET A.DateLost = CAST(C.DateCreated AS VARCHAR)
	FROM @ReportRepords A
	INNER JOIN @LostStatusDetails B ON A.IdLead = B.IdLead
	INNER JOIN LeadActivity C WITH (NOLOCK) ON B.LastActivity = C.IdLeadActivity

	INSERT INTO @ReportRepords (
		IdLead
		,CustomerName
		,[Status]
		,DateActive
		,DateLost
		,LastActivity
		,TotalActivity
		,ReasonLost
		,CSMAgent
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

	DECLARE @StatusCountDetails AS TABLE (
		Id INT Identity
		,[Status] VARCHAR(200)
		,[Count] INT
		)

	INSERT INTO @StatusCountDetails (
		[Status]
		,[Count]
		)
	SELECT [Status]
		,COUNT([status])
	FROM @ReportRepords
	WHERE ISNULL([Status], '') <> ''
	GROUP BY [Status]

	DECLARE @LotStatusCountDetails AS TABLE (
		Id INT Identity
		,[Status] VARCHAR(200)
		,[Count] INT
		)

	INSERT INTO @LotStatusCountDetails (
		[Status]
		,[Count]
		)
	SELECT [Status]
		,[Count]
	FROM @StatusCountDetails
	WHERE [Status] = 'Lost'

	DECLARE @CSMCountDetails AS TABLE (
		Id INT Identity
		,[CSMAgent] VARCHAR(200)
		,[Count] INT
		)

	INSERT INTO @CSMCountDetails (
		[CSMAgent]
		,[Count]
		)
	SELECT CASE 
			WHEN ISNULL([CSMAgent], '') = ''
				THEN 'No Agent'
			ELSE [CSMAgent]
			END
		,COUNT([CSMAgent])
	FROM @ReportRepords
	WHERE [Status] = 'Lost'
	GROUP BY CSMAgent

	DECLARE @MinId INT = 1
		,@MaxId INT
		,@StatusCount VARCHAR(300)
		,@LostStatusCount VARCHAR(300)
		,@LostCSMCount VARCHAR(300)

	SET @MaxId = (
			SELECT MAX(Id)
			FROM @CSMCountDetails
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @StatusCount = (
				SELECT [Status] + ' - ' + CAST([Count] AS VARCHAR)
				FROM @StatusCountDetails
				WHERE Id = @MinId
				)
		SET @LostStatusCount = (
				SELECT 'Total ' + [Status] + ' - ' + CAST([Count] AS VARCHAR)
				FROM @LotStatusCountDetails
				WHERE Id = @MinId
				)
		SET @LostCSMCount = (
				SELECT [CSMAgent] + ' - ' + CAST([Count] AS VARCHAR)
				FROM @CSMCountDetails
				WHERE Id = @MinId
				)

		INSERT INTO @ReportRepords (
			STATUS
			,DateLost
			,CSMAgent
			)
		SELECT @StatusCount
			,@LostStatusCount
			,@LostCSMCount

		SET @MinId = @MinId + 1
	END

	SELECT '<center>' + ISNULL(CustomerName, '') + '</center>' AS [Company Name]
		,'<center>' + ISNULL([Status], '') + '</center>' AS [Status]
		,'<center>' + ISNULL(DateActive, '') + '</center>' AS [Date Active]
		,'<center>' + ISNULL(DateLost, '') + '</center>' AS [Date Lost]
		,'<center>' + ISNULL(LastActivity, '') + '</center>' AS [Last Activity]
		,'<center>' + ISNULL(TotalActivity, '') + '</center>' AS [Total Activity]
		,'<center>' + ISNULL(ReasonLost, '') + '</center>' AS [Reason Lost]
		,'<center>' + ISNULL(CSMAgent, '') + '</center>' AS [CSM Agent]
	FROM @ReportRepords
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetCustomerLostLegal
	TO [crm]