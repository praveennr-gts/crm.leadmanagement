SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GTS_GetDealCommissionV2] @IdAccountGroup INT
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
		,[Sales Agent Name] VARCHAR(500)
		,[Date Closed] DATE
		,[Affinity Revenue] INT
		,[Xcelerate Revenue] INT
		,[Commission] INT
		,[Lead Type] VARCHAR(200)
		,[Paid Date] DATETIME
		)

	-------------------------------------------------------------------------
	-- Clean Dates
	-------------------------------------------------------------------------
	SET @EndDate = DATEADD(D, 1, @EndDate)

	-------------------------------------------------------------------------
	-- Get Customers & Agent & Closed Date
	-------------------------------------------------------------------------
	INSERT INTO #ClosedDeals (
		[IdLead]
		,[Customer Name]
		,[Sales Agent Name]
		,[Date Closed]
		,[Affinity Revenue]
		,[Xcelerate Revenue]
		,[Commission]
		,[Lead Type]
		,[Paid Date]
		)
	SELECT [IdLead] = a.IdLead
		,[Customer Name] = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
		,[Sales Agent Name] = LTRIM(RTRIM(ISNULL(d.AgentNameFirst + ' ', '') + ISNULL(d.AgentNameLast, '')))
		,[Date Closed] = a.ClosingDate
		,[Affinity Revenue] = CASE 
			WHEN a.AddressDisplay = 'Affinity'
				THEN a.ContractPrice
			ELSE 0
			END
		,[Xcelerate Revenue] = CASE 
			WHEN a.AddressDisplay = 'Xcelerate'
				THEN a.ContractPrice
			ELSE 0
			END
		,[Commission] = a.CommissionBuy + a.CommissionList
		,[Lead Type] = LT.Name
		,[Paid Date] = a.PaidDate
	FROM dbo.Deal a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	INNER JOIN dbo.Cache_Agent d ON a.IdAgentList = d.IdAgent
	INNER JOIN dbo.GTS_CustomerInfo e ON a.IdLead = e.IdLead
	INNER JOIN dbo.LeadType LT ON b.IdLeadType = LT.IdLeadType
	LEFT JOIN @IdAgent T ON a.IdAgentList = T.Value
	WHERE a.ContractPrice IS NOT NULL
		AND a.ContractPrice > 0
		AND a.IdAccount = @IdAccount
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.ClosingDate >= @StartDate
		AND a.ClosingDate < @EndDate
		AND a.IdDealStatus = 20
		AND a.Active = 'Y'
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)

	-------------------------------------------------------------------------
	-- Get Affinity Revenue
	-------------------------------------------------------------------------
	--UPDATE a
	--	SET [Affinity Revenue] = b.ContractPrice
	--	FROM #ClosedDeals a
	--		INNER JOIN dbo.Deal b
	--			ON a.IdLead = b.IdLead
	--WHERE b.AddressDisplay='Affinity'
	--AND b.ClosingDate >= @StartDate
	--		AND b.ClosingDate < @EndDate
	-------------------------------------------------------------------------
	-- Get Xcelerate Revenue
	-------------------------------------------------------------------------
	--UPDATE a
	--	SET [Xcelerate Revenue] = b.ContractPrice
	--	FROM #ClosedDeals a
	--		INNER JOIN dbo.Deal b
	--			ON a.IdLead = b.IdLead
	--	WHERE b.AddressDisplay='Xcelerate'
	--	AND b.ClosingDate >= @StartDate
	--		AND b.ClosingDate < @EndDate
	---------------------------------------------------------------------------
	--	-- Get Affinity,Xcelerate  Implementation 
	---------------------------------------------------------------------------
	--UPDATE a
	--	SET [Affinity Implementation] = b.Implementation_Affinity,
	--	[Xcelerate Implementation] = b.Implementation_Xcelerate
	--		FROM #ClosedDeals a
	--			INNER JOIN dbo.GTS_CustomerInfo b
	--				ON a.IdLead = b.IdLead
	-------------------------------------------------------------------------
	-- Return Info
	-------------------------------------------------------------------------
	SELECT DISTINCT [Customer Name]
		,[Sales Agent Name]
		,
		--[Lead Type],
		---[Lead Type] ,
		--[Date Closed] AS [SUBTOTALKEY_Date Closed]	,
		[SUBTOTALKEY_Date Closed] = CONVERT(VARCHAR, CONVERT(DATE, [Date Closed]))
		,
		--= (CASE WHEN DATEPART(MONTH,[Date Closed]) < 10 THEN '0' ELSE '' END)
		--+ CONVERT(VARCHAR,DATEPART(MONTH,[Date Closed]))
		--+ '/'
		--+ CONVERT(VARCHAR,DATEPART(YEAR,[Date Closed])),
		--[Lead Type] AS [SUBTOTAL_Lead Type],
		[Affinity Revenue] AS [SUBTOTAL_Affinity Revenue]
		,[Xcelerate Revenue] AS [SUBTOTAL_Xcelerate Revenue]
		,
		--[Affinity Implementation] AS [SUBTOTAL_Affinity Implementation],
		--[Xcelerate Implementation] AS [SUBTOTAL_Xcelerate Implementation],
		[Commission] AS [SUBTOTAL_Commission]
		,[Paid Date] AS [SUBTOTAL_Paid Date]
	--[Lead Type]
	FROM #ClosedDeals
	WHERE [Sales Agent Name] <> ''
		OR @AgentFlag = 0
	ORDER BY [SUBTOTALKEY_Date Closed] ASC
END
GO

GRANT EXEC
	ON [usp_Report_GTS_GetDealCommissionV2]
	TO CRM