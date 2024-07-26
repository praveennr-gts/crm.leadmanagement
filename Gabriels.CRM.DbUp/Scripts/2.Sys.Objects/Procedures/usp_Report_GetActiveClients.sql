SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetActiveClients] @IdAccountGroup INT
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

	DECLARE @ReportRecords AS TABLE (
		IdLead INT
		,IdContact INT
		,CustomerName VARCHAR(500)
		,[Status] VARCHAR(200)
		,DateActive VARCHAR(200)
		,Tags VARCHAR(MAX)
		,CSMAgent VARCHAR(200)
		)

	INSERT INTO @ReportRecords (
		IdLead
		,IdContact
		,CustomerName
		,[Status]
		,CSMAgent
		)
	SELECT DISTINCT B.IdLead
		,A.IdContact
		,ISNULL(A.FirstName, '') + ' ' + ISNULL(A.LastName, '')
		,C.[Name]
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
			1000
			,1200
			,1800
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
		,IdLeadActivity INT
		)

	INSERT INTO @ActivityDetails (
		IdLead
		,IdLeadActivity
		)
	SELECT A.IdLead
		,MIN(B.IdLeadActivity)
	FROM @ReportRecords A
	INNER JOIN LeadActivity B WITH (NOLOCK) ON A.IdLead = B.IdLead
	WHERE B.ActivityType = 40
		AND B.Comments IN (
			'Active'
			,'Lost'
			,'Implementation'
			,'Legal'
			,'Early Termination'
			,'Localization'
			)
	GROUP BY A.IdLead

	UPDATE A
	SET A.DateActive = CAST(C.DateCreated AS VARCHAR)
	FROM @ReportRecords A
	INNER JOIN @ActivityDetails B ON A.IdLead = B.IdLead
	INNER JOIN LeadActivity C WITH (NOLOCK) ON B.IdleadActivity = C.IdleadActivity

	DECLARE @TagDetails AS TABLE (
		IdContact INT
		,Tags VARCHAR(MAX)
		)

	INSERT INTO @TagDetails (
		IdContact
		,Tags
		)
	SELECT A.IdContact
		,Stuff((
				SELECT ', ' + C.Name
				FROM ContactTag B WITH (NOLOCK)
				INNER JOIN Configuration_Tags C WITH (NOLOCK) ON B.IdTag = C.IdTag
				WHERE A.IdContact = B.IdContact
					AND C.Name IN (
						'Affinity'
						,'Affinity Custom'
						,'Affinity Pro'
						,'Velocity Custom'
						,'Velocity Pro'
						)
				FOR XML PATH('')
				), 1, 1, '') AS Tags
	FROM @ReportRecords A
	WHERE A.STATUS IN (
			'Active'
			,'Implementation'
			)

	INSERT INTO @TagDetails (
		IdContact
		,Tags
		)
	SELECT A.IdContact
		,Stuff((
				SELECT ', ' + C.Name
				FROM ContactTag B WITH (NOLOCK)
				INNER JOIN Configuration_Tags C WITH (NOLOCK) ON B.IdTag = C.IdTag
				WHERE A.IdContact = B.IdContact
					AND C.Name IN (
						'GTS Customer'
						,'Non-GTS Customer'
						)
				FOR XML PATH('')
				), 1, 1, '') AS Tags
	FROM @ReportRecords A
	WHERE A.STATUS = 'Localization'

	UPDATE A
	SET A.Tags = B.Tags
	FROM @ReportRecords A
	INNER JOIN @TagDetails B ON A.IdContact = B.IdContact

	INSERT INTO @ReportRecords (
		IdLead
		,IdContact
		,CustomerName
		,[Status]
		,DateActive
		,Tags
		,CSMAgent
		)
	SELECT ''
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
	FROM @ReportRecords
	WHERE ISNULL([Status], '') <> ''
	GROUP BY [Status]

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
	FROM @ReportRecords
	WHERE ISNULL([Status],'') <> ''
	GROUP BY CSMAgent

	DECLARE @MinId INT = 1
		,@MaxId INT
		,@StatusCount VARCHAR(300)
		,@StatusCSMCount VARCHAR(300)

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
		SET @StatusCSMCount = (
				SELECT [CSMAgent] + ' - ' + CAST([Count] AS VARCHAR)
				FROM @CSMCountDetails
				WHERE Id = @MinId
				)

		INSERT INTO @ReportRecords (
			STATUS
			,CSMAgent
			)
		SELECT @StatusCount
			,@StatusCSMCount

		SET @MinId = @MinId + 1
	END

	SELECT '<center>' + ISNULL(CustomerName, '') + '</center>' AS [Company Name]
		,'<center>' + ISNULL([Status], '') + '</center>' AS [Status]
		,'<center>' + ISNULL(DateActive, '') + '</center>' AS [Active Date]
		,'<center>' + ISNULL(Tags, '') + '</center>' AS [Tags]
		,'<center>' + ISNULL(CSMAgent, '') + '</center>' AS [CSM Agent]
	FROM @ReportRecords
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetActiveClients
	TO [crm]