SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_GetCustomerClosedDeals] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	-------------------------------------------------------------------------
	-- Temp Tables
	-------------------------------------------------------------------------
	CREATE TABLE #ClosedDeals (
		[IdLead] INT
		,[Customer Name] VARCHAR(500)
		,[Closed Deal] DATE
		,[1st Conversation] DATE
		,[Presentation Delivered] DATE
		,[Proposal Delivered] DATE
		,[Contract Sent] DATE
		,[Contract Received] DATE
		)

	-------------------------------------------------------------------------
	-- Clean Dates
	-------------------------------------------------------------------------
	--IF @StartDate = @EndDate
	--	BEGIN
	SET @EndDate = DATEADD(D, 1, @EndDate)

	--END
	-------------------------------------------------------------------------
	-- Get Customers & Latest Closed Date
	-------------------------------------------------------------------------
	INSERT INTO #ClosedDeals (
		[IdLead]
		,[Closed Deal]
		)
	SELECT [IdLead] = IdLead
		,[Closed Deal] = MIN(DateCreated)
	FROM dbo.LeadActivity
	WHERE ActivityType = 40 --Status Changed
		AND Comments = 'Closed'
		AND IdLead IN (
			SELECT IdLead
			FROM dbo.GTS_CustomerInfo
			)
		AND DateCreated >= @StartDate
		AND DateCreated < @EndDate
		AND (
			@AgentFlag = 0
			OR IdAgent IN (
				SELECT value
				FROM @IdAgent
				)
			)
	GROUP BY IdLead
		-------------------------------------------------------------------------
		-- Get All Other Dates
		-------------------------------------------------------------------------
		;

	WITH #Activities
	AS (
		SELECT IdLead
			,Activity = CASE 
				WHEN ActivityType IN (
						20
						,21
						)
					THEN '1st Conversation'
				WHEN ActivityType = 110
					THEN 'Presentation Delivered'
				WHEN ActivityType = 200
					THEN 'Proposal Delivered'
				WHEN ActivityType = 300
					THEN 'Contract Sent'
				WHEN ActivityType = 2410
					THEN 'Contract Received'
				END
			,DateCreated = DateCreated
		FROM LeadActivity
		WHERE ActivityType IN (
				20
				,21
				,110
				,200
				,300
				,2410
				)
			AND IdLead IN (
				SELECT IdLead
				FROM #ClosedDeals
				)
		)
		,#FirstActivities
	AS (
		SELECT IdLead
			,Activity
			,DateCreated = MIN(DateCreated)
		FROM #Activities
		GROUP BY IdLead
			,Activity
		)
	UPDATE a
	SET [1st Conversation] = b.DateCreated
		,[Presentation Delivered] = c.DateCreated
		,[Proposal Delivered] = d.DateCreated
		,[Contract Sent] = e.DateCreated
		,[Contract Received] = f.DateCreated
	FROM #ClosedDeals a
	LEFT JOIN #FirstActivities b ON a.IdLead = b.IdLead
		AND b.Activity = '1st Conversation'
	LEFT JOIN #FirstActivities c ON a.IdLead = c.IdLead
		AND c.Activity = 'Presentation Delivered'
	LEFT JOIN #FirstActivities d ON a.IdLead = d.IdLead
		AND d.Activity = 'Proposal Delivered'
	LEFT JOIN #FirstActivities e ON a.IdLead = e.IdLead
		AND e.Activity = 'Contract Sent'
	LEFT JOIN #FirstActivities f ON a.IdLead = f.IdLead
		AND f.Activity = 'Contract Received'

	-------------------------------------------------------------------------
	-- Customer Name
	-------------------------------------------------------------------------
	UPDATE a
	SET [Customer Name] = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
	FROM #ClosedDeals a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact

	-------------------------------------------------------------------------
	-- Return Info
	-------------------------------------------------------------------------
	SELECT [Customer Name]
		,[Closed Deal] = CONVERT(VARCHAR(50), [Closed Deal], 101)
		,[1st Conversation] = CONVERT(VARCHAR(50), [1st Conversation], 101)
		,[Presentation Delivered] = CONVERT(VARCHAR(50), [Presentation Delivered], 101)
		,[Proposal Delivered] = CONVERT(VARCHAR(50), [Proposal Delivered], 101)
		,[Contract Sent] = CONVERT(VARCHAR(50), [Contract Sent], 101)
		,[Contract Received] = CONVERT(VARCHAR(50), [Contract Received], 101)
	FROM #ClosedDeals
	ORDER BY [Closed Deal]
END
GO

GRANT EXEC
	ON [usp_Report_GetCustomerClosedDeals]
	TO CRM