SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetSiteImplementation') IS NOT NULL
	DROP PROCEDURE usp_Report_GetSiteImplementation
GO

CREATE PROCEDURE [dbo].[usp_Report_GetSiteImplementation] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1;

	WITH #Customers
	AS (
		SELECT [Site] = b.FirstName + ' ' + b.LastName
			,[CSM] = ca.AgentNameFirst
			,[Step 1] = CONVERT(VARCHAR, c.DateCreated, 101)
			,--[STEP 1: Contract Received]
			[Step 2] = CONVERT(VARCHAR, d.DateCreated, 101)
			,--[STEP 2: Beta Site Delivered]
			[Step 3] = CONVERT(VARCHAR, e.DateCreated, 101)
			,--[STEP 3: Site Implementation Deliverables Received]
			[Step 4] = CONVERT(VARCHAR, f.DateCreated, 101)
			,--[STEP 4: Soft Launch Delivered]
			[Implementation Cycle] = CASE 
				WHEN ci.ImplementationCycle IS NULL
					THEN 'N/A'
				ELSE CONVERT(VARCHAR, ci.ImplementationCycle)
				END
			,[Estimated Monthly Powering] = ISNULL(ci.Powering_Affinity, 0) + ISNULL(ci.Powering_Xcelerate, 0)
			,[Implementation Days] = CASE 
				WHEN c.DateCreated IS NULL
					THEN 'N/A'
				ELSE CONVERT(VARCHAR, DATEDIFF(DAY, d.DateCreated, ISNULL(g.DateCreated, GETDATE())))
				END
			,[Projected Launch Date] = CASE 
				WHEN ci.EstimatedLaunchDate IS NULL
					THEN 'N/A'
				ELSE CONVERT(VARCHAR, ci.EstimatedLaunchDate, 101)
				END
		FROM dbo.Lead a WITH (NOLOCK)
		INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
		LEFT JOIN dbo.GTS_CustomerInfo ci WITH (NOLOCK) ON a.IdLead = ci.IdLead
		LEFT JOIN dbo.GTS_CustomerLaunch c WITH (NOLOCK) ON a.IdLead = c.IdLead
			AND c.IdLaunchStatus = 100 -- Kick Off Call
		LEFT JOIN dbo.GTS_CustomerLaunch d WITH (NOLOCK) ON a.IdLead = d.IdLead
			AND d.IdLaunchStatus = 200
		LEFT JOIN dbo.GTS_CustomerLaunch e WITH (NOLOCK) ON a.IdLead = e.IdLead
			AND e.IdLaunchStatus = 300
		LEFT JOIN dbo.GTS_CustomerLaunch f WITH (NOLOCK) ON a.IdLead = f.IdLead
			AND f.IdLaunchStatus = 500
		LEFT JOIN dbo.GTS_CustomerLaunch g WITH (NOLOCK) ON a.IdLead = g.IdLead
			AND g.IdLaunchStatus = 1000
		LEFT JOIN dbo.Cache_Agent ca WITH (NOLOCK) ON b.IdAgent = ca.IdAgent
		LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
		WHERE b.IdContactStatus = 1200
			AND (
				@AgentFlag = 0
				OR T.Value IS NOT NULL
				)
		)
	SELECT [SITE] = [Site]
		,[CSM] = [CSM]
		,[STEP 1: Contract Received] = [Step 1]
		,[STEP 2: Beta Site Delivered] = CASE 
			WHEN [Step 2] IS NULL
				THEN ''
			ELSE [Step 2] + ' (' + CONVERT(VARCHAR, DATEDIFF(DAY, [Step 1], [Step 2])) + ')'
			END
		,[STEP 3: Site Implementation Deliverables Received] = [Step 3]
		,[STEP 4: Soft Launch Delivered] = [Step 4]
		,[Implementation Cycle] = [Implementation Cycle]
		,[Powering Fee] = [Estimated Monthly Powering]
		,[Implementation Days] = CASE 
			WHEN ISNUMERIC([Implementation Cycle]) = 1
				AND ISNUMERIC([Implementation Days]) = 1
				THEN (
						CASE 
							WHEN CONVERT(INT, [Implementation Cycle]) < CONVERT(INT, [Implementation Days])
								THEN '<span style="color:red; font-weight:bold">' + [Implementation Days] + '</span>'
							ELSE [Implementation Days]
							END
						)
			ELSE [Implementation Days]
			END
		,[Projected Launch Date]
	FROM #Customers
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetSiteImplementation
	TO [crm]