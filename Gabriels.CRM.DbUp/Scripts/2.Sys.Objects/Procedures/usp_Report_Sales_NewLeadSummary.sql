SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_Sales_NewLeadSummary] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@IdAgent VARCHAR(50) = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
AS
BEGIN
	DECLARE @BaseData TABLE (
		IdAgent VARCHAR(50)
		,AgentName VARCHAR(100)
		,ContactName VARCHAR(200)
		,DateEntered DATE
		,LeadType VARCHAR(50)
		,Flag VARCHAR(MAX)
		,LeadStatus VARCHAR(200)
		,StatusDate DATE
		,DataType CHAR(1)
		)

	SELECT *
	INTO #TempData
	FROM (
		SELECT DISTINCT CA.IdAgent
			,CA.AgentNameFirst + ' ' + ISNULL(CA.AgentNameLast, '') AgentName
			,C.FirstName + ' ' + C.LastName ContactName
			,CAST(C.DateCreated AS DATE) DateCreated
			,LT.Name LeadType
			,ISNULL(L.LeadFlag, '') LeadFlag
			,LS.Name LeadStatus
			,CAST(ISNULL(LA.DateCreated, C.DateCreated) AS DATE) StatusDate
		FROM Lead L
		INNER JOIN Contact C ON L.IdContact = C.IdContact
		INNER JOIN LeadType LT ON L.IdLeadType = LT.IdLeadType
		INNER JOIN LeadStatus LS ON L.IdLeadStatus = LS.IdLeadStatus
		INNER JOIN Cache_Agent CA ON CA.IdAccountGroup = C.IdAccountGroup
			AND CA.IdAgent = C.IdAgent
		LEFT JOIN LeadActivity LA ON L.IdLead = LA.IdLead
			AND LA.Comments = LS.Name
			AND LA.ActivityType = 40
		WHERE C.IdAccount = @IdAccount
			AND C.IdAccountGroup = @IdAccountGroup
			AND C.DateCreated >= '2018-01-01'
			AND (
				C.IdAgent = @IdAgent
				OR @IdAgent IS NULL
				)
			AND (
				ISNULL(@StartDate, C.DateCreated) <= C.DateCreated
				AND ISNULL(@EndDate, C.DateCreated) >= C.DateCreated
				)
		) Z

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM #TempData
			)
	BEGIN
		SELECT '<span style=''display:block;text-align:center''>No data found</span>' Message

		RETURN
	END

	UPDATE #TempData
	SET LeadFlag = REPLACE(LeadFlag, 'NULL', '')

	INSERT INTO @BaseData (
		IdAgent
		,AgentName
		,DataType
		)
	SELECT DISTINCT IdAgent
		,AgentName
		,'M'
	FROM #TempData

	INSERT INTO @BaseData
	SELECT *
		,''
	FROM #TempData

	SELECT CASE 
			WHEN DataType = 'M'
				THEN AgentName
			ELSE '<span style=''display:block;text-align:right''>' + ContactName + '</span>'
			END ' '
		,'<span style=''display:block;text-align:center''>' + CONVERT(VARCHAR(20), DateEntered, 110) + '</span>' [Date Entered]
		,'<span style=''display:block;text-align:center''>' + ISNULL(LeadType, '') + '</span>' [Lead Type]
		,'<span style=''display:block;text-align:center''>' + ISNULL(Flag, '') + '</span>' [Platform]
		,'<span style=''display:block;text-align:center''>' + ISNULL(LeadStatus, '') + '</span>' [Current Status]
		,'<span style=''display:block;text-align:center''>' + CONVERT(VARCHAR(20), StatusDate, 110) + '</span>' [Status Date]
	FROM @BaseData
	ORDER BY IdAgent ASC
		,DataType DESC
		,DateEntered DESC
END
GO

GRANT EXEC
	ON [usp_Report_Sales_NewLeadSummary]
	TO CRM