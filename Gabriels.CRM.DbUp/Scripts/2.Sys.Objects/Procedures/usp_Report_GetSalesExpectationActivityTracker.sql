SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetSalesExpectationActivityTracker] --434,435,'','2018-02-01','2018-02-28',NULL
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	DECLARE @WeekDay INT
		,@Calls_Unique_Weekly INT
		,@Call_Weekly INT
		,@Present_Sch_Weekly INT
		,@Present_Del_Weekly INT
		,@TotalCalls_Weekly INT
		,@Agreements_Weekly INT
		,@MonthDay INT
		,@Calls_Unique_Monthly INT
		,@Call_Monthly INT
		,@Present_Sch_Monthly INT
		,@Present_Del_Monthly INT
		,@TotalCalls_Monthly INT
		,@Agreements_Monthly INT

	CREATE TABLE #ActivityType (
		IdAgent VARCHAR(50)
		,ActivityType VARCHAR(500)
		,[Current Week Total] INT
		,[Weekly Expectation] INT
		,[Weekly Variance] INT
		,[Current Month Total] INT
		,[Monthly Expectation] INT
		,[Monthly Variance] INT
		,Flag CHAR(1)
		)

	DECLARE @Agents TABLE (
		Id INT IDENTITY(1, 1)
		,IdAgent VARCHAR(50)
		,AgentName VARCHAR(200)
		)
	DECLARE @MinID INT = 1
		,@MaxId INT
		,@AgentId VARCHAR(50)
		,@AgentName VARCHAR(200)

	INSERT INTO @Agents (
		IdAgent
		,AgentName
		)
	SELECT AC.IdAgent
		,A.FirstName + ' ' + ISNULL(A.LastName, '')
	FROM Appuser A
	INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
		AND AC.IsDefault = 1
	INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R ON ACR.IdRole = R.IdRole
	LEFT JOIN @IdAgent T ON AC.IdAgent = T.Value
	WHERE R.IdWebsite = 434
		AND R.RoleName IN ('Sales Agent')
		AND A.Active = 'Y'
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)

	SELECT @MaxId = MAX(Id)
	FROM @Agents

	WHILE (@MinID <= @MaxId)
	BEGIN
		SELECT @AgentId = IdAgent
			,@AgentName = AgentName
		FROM @Agents
		WHERE Id = @MinID

		INSERT INTO #ActivityType
		SELECT @AgentId
			,@AgentName
			,NULL
			,NULL
			,NULL
			,NULL
			,NULL
			,NULL
			,'M'
		
		UNION ALL
		
		SELECT @AgentId
			,'Total Unique Contact Calls'
			,0
			,150
			,150
			,0
			,600
			,600
			,''
		
		UNION ALL
		
		SELECT @AgentId
			,'Called - Conversation with Decision Maker'
			,0
			,10
			,10
			,0
			,40
			,40
			,''
		
		UNION ALL
		
		SELECT @AgentId
			,'Presentation Scheduled'
			,0
			,5
			,5
			,0
			,20
			,20
			,''
		
		UNION ALL
		
		SELECT @AgentId
			,'Presentation Delivered'
			,0
			,3
			,3
			,0
			,12
			,12
			,''
		
		UNION ALL
		
		SELECT @AgentId
			,'Agreements Signed'
			,''
			,''
			,''
			,''
			,2
			,2
			,''
		
		UNION ALL
		
		SELECT @AgentId
			,'Total Contact Activity'
			,NULL
			,NULL
			,NULL
			,NULL
			,NULL
			,NULL
			,''

		SET @MinID = @MinID + 1
	END

	SELECT @WeekDay = DATEPART(DW, GETDATE()) - 2

	IF (@WeekDay = - 1)
		SET @WeekDay = 6

	SELECT @MonthDay = DAY(GETDATE())

	SELECT C.IdAgent
		,d.Description
		,C.DateCreated
		,C.IdLead
	INTO #Logs
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN LeadActivity c WITH (NOLOCK) ON b.IdLead = c.IdLead
	INNER JOIN @Agents S ON S.IdAgent = C.IdAgent
	LEFT JOIN ActivityType d ON c.ActivityType = d.ActivityType
	LEFT JOIN @IdAgent T ON C.IdAgent = T.Value
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND c.DateCreated >= CAST(CAST(GETDATE() - @MonthDay AS DATE) AS DATETIME)

	UPDATE AT
	SET AT.[Current Week Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(DISTINCT IdLead) CNT
		FROM #Logs
		WHERE Description LIKE '%Call%'
			AND DateCreated >= CAST(CAST(GETDATE() - @WeekDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Total Unique Contact Calls'

	UPDATE AT
	SET AT.[Current Week Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description LIKE 'Call%Decision Maker'
			AND DateCreated >= CAST(CAST(GETDATE() - @WeekDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Called - Conversation with Decision Maker'

	UPDATE AT
	SET AT.[Current Week Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description LIKE '%Presentation Scheduled%'
			AND DateCreated >= CAST(CAST(GETDATE() - @WeekDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Presentation Scheduled'

	UPDATE AT
	SET AT.[Current Week Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description LIKE '%Presentation Delivered%'
			AND DateCreated >= CAST(CAST(GETDATE() - @WeekDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Presentation Delivered'

	UPDATE AT
	SET AT.[Current Week Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description LIKE '%Agreements Delivered%'
			AND DateCreated >= CAST(CAST(GETDATE() - @WeekDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Agreements Signed'

	UPDATE AT
	SET AT.[Current Week Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description NOT LIKE '%Lead%'
			AND DateCreated >= CAST(CAST(GETDATE() - @WeekDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Total Contact Activity'

	UPDATE AT
	SET AT.[Current Month Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(DISTINCT IdLead) CNT
		FROM #Logs
		WHERE Description LIKE '%Call%'
			AND DateCreated >= CAST(CAST(GETDATE() - @MonthDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Total Unique Contact Calls'

	UPDATE AT
	SET AT.[Current Month Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description LIKE 'Call%Decision Maker'
			AND DateCreated >= CAST(CAST(GETDATE() - @MonthDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Called - Conversation with Decision Maker'

	UPDATE AT
	SET AT.[Current Month Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description LIKE '%Presentation Scheduled%'
			AND DateCreated >= CAST(CAST(GETDATE() - @MonthDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Presentation Scheduled'

	UPDATE AT
	SET AT.[Current Month Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description LIKE '%Presentation Delivered%'
			AND DateCreated >= CAST(CAST(GETDATE() - @MonthDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Presentation Delivered'

	UPDATE AT
	SET AT.[Current Month Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description LIKE '%Agreements Delivered%'
			AND DateCreated >= CAST(CAST(GETDATE() - @MonthDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Agreements Signed'

	UPDATE AT
	SET AT.[Current Month Total] = M.CNT
	FROM #ActivityType AT
	INNER JOIN (
		SELECT IdAgent
			,COUNT(IdLead) CNT
		FROM #Logs
		WHERE Description NOT LIKE '%Lead%'
			AND DateCreated >= CAST(CAST(GETDATE() - @MonthDay AS DATE) AS DATETIME)
		GROUP BY IdAgent
		) M ON M.IdAgent = AT.IdAgent
		AND AT.ActivityType = 'Total Contact Activity'

	/*INSERT INTO #ActivityType
SELECT 'Total Unique Contact Calls',@Calls_Unique_Weekly,150,150-ISNULL(@Calls_Unique_Weekly,0),@Calls_Unique_Monthly,600,600 - ISNULL(@Calls_Unique_Monthly,0)
UNION ALL
SELECT 'Called - Conversation with Decision Maker',@Call_Weekly,10,10 - ISNULL(@Call_Weekly,0),@Call_Monthly,40,40-ISNULL(@Call_Monthly,0)
UNION ALL
SELECT 'Presentation Scheduled',@Present_Sch_Weekly,5,5-ISNULL(@Present_Sch_Weekly,0),@Present_Sch_Monthly,20,20-ISNULL(@Present_Sch_Monthly,0)
UNION ALL
SELECT 'Presentation Delivered',@Present_Del_Weekly,3,3-ISNULL(@Present_Del_Weekly,0),@Present_Del_Monthly,12,12-ISNULL(@Present_Del_Monthly,0)
UNION ALL
SELECT 'Agreements Signed',@Agreements_Weekly,'','',@Agreements_Monthly,2,2-ISNULL(@Agreements_Monthly,0)*/
	SELECT CASE 
			WHEN Flag = 'M'
				THEN '<span style=''text-align:right;display: block;''><b>' + ActivityType + '</b></span>'
			ELSE '<span style=''text-align:left;display: block;''>' + ActivityType + '</span>'
			END ActivityType
		,[Current Week Total]
		,--as [TOTAL_Current Week Total],
		[Weekly Expectation]
		,--as [Total_Weekly Expectation],
		CASE 
			WHEN ActivityType != 'Total Contact Activity'
				THEN [Weekly Expectation] - [Current Week Total]
			ELSE NULL
			END AS [Weekly Variance]
		,[Current Month Total]
		,--as [TOTAL_Current Month Total],
		[Monthly Expectation]
		,--as [Total_Monthly Expectation],
		CASE 
			WHEN ActivityType != 'Total Contact Activity'
				THEN [Monthly Expectation] - [Current Month Total]
			ELSE NULL
			END AS [Monthly Variance]
	FROM #ActivityType
	ORDER BY IdAgent
		,Flag DESC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetSalesExpectationActivityTracker
	TO [crm]