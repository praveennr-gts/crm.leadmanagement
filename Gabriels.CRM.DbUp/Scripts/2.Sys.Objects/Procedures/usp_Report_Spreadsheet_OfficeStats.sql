SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_Spreadsheet_OfficeStats]
	--[usp_Report_Spreadsheet_OfficeStats] 10,948,3,'9/28/2018','9/28/2018'
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdLeadReferralStatus VARCHAR(100) = NULL
	,@IdLeadReferralOffice VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @IdAccountGroup1 INT
		,@IdAccount1 INT
		,@AllLeads INT

	CREATE TABLE #AccountValues (
		IdNo INT IDENTITY(1, 1)
		,Value VARCHAR(50)
		)

	INSERT INTO #AccountValues (Value)
	SELECT Value
	FROM dbo.Split(@IdLeadReferralOffice, '^')

	SELECT @IdAccountGroup1 = Value
	FROM #AccountValues
	WHERE IdNo = 1

	SELECT @IdAccount1 = Value
	FROM #AccountValues
	WHERE IdNo = 2

	SELECT @AllLeads = Count(a.Idlead)
	FROM dbo.Lead_ReferralInfo a
	INNER JOIN Cache_Agent b ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst + ' ' + b.Agentnamelast))
		AND b.IdWebsite = 258
	INNER JOIN Cache_ParentAccounts e ON b.IdAccount = e.IdAccount
		AND e.IdWebsite = 258
	INNER JOIN Lead_ReferralStatuses c ON a.[Status] = CAST(c.IdStatus AS VARCHAR)
	WHERE a.Active = 1
		AND a.DATE >= @StartDate
		AND a.DATE <= @EndDate
		AND a.STATUS = ISNULL(@IdLeadReferralStatus, a.STATUS)
		AND 1 = CASE 
			WHEN @IdLeadReferralOffice IS NULL
				THEN 1
			WHEN b.IdAccount = @IdAccount1
				THEN 1
			ELSE 0
			END

	---select  @AllLeads
	SELECT e.IdAccount
		,e.OfficeName AS Office
		,Category
		,Count(*) AS LeadCount
	INTO #LeadCount
	FROM dbo.Lead_ReferralInfo a
	INNER JOIN Cache_Agent b ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst + ' ' + b.Agentnamelast))
		AND b.IdWebsite = 258
	INNER JOIN Cache_ParentAccounts e ON b.IdAccount = e.IdAccount
		AND e.IdWebsite = 258
	INNER JOIN Lead_ReferralStatuses c ON a.[Status] = CAST(c.IdStatus AS VARCHAR)
	WHERE a.Active = 1
		AND a.DATE >= @StartDate
		AND a.DATE <= @EndDate
		AND a.STATUS = ISNULL(@IdLeadReferralStatus, a.STATUS)
		AND 1 = CASE 
			WHEN @IdLeadReferralOffice IS NULL
				THEN 1
			WHEN b.IdAccount = @IdAccount1
				THEN 1
			ELSE 0
			END
	GROUP BY e.IdAccount
		,e.OfficeName
		,Category

	SELECT e.IdAccount
		,e.OfficeName AS Office
		,Category
		,Count(*) AS LeadCountClosed
	INTO #LeadCountClosed
	FROM dbo.Lead_ReferralInfo a
	INNER JOIN Cache_Agent b ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst + ' ' + b.Agentnamelast))
		AND b.IdWebsite = 258
	INNER JOIN Cache_ParentAccounts e ON b.IdAccount = e.IdAccount
		AND e.IdWebsite = 258
	INNER JOIN Lead_ReferralStatuses c ON a.[Status] = CAST(c.IdStatus AS VARCHAR)
	WHERE a.Active = 1
		AND a.DATE >= @StartDate
		AND a.DATE <= @EndDate
		AND a.STATUS = ISNULL(@IdLeadReferralStatus, a.STATUS)
		AND 1 = CASE 
			WHEN @IdLeadReferralOffice IS NULL
				THEN 1
			WHEN b.IdAccount = @IdAccount1
				THEN 1
			ELSE 0
			END
		AND a.STATUS = cast(1 AS VARCHAR)
	GROUP BY e.IdAccount
		,e.OfficeName
		,Category

	---select * from #LeadCountClosed order by IdAccount,Office,Category
	SELECT e.IdAccount
		,e.OfficeName AS Office
		,Category
		,Count(*) AS LeadCountLeased
	INTO #LeadCountLeased
	FROM dbo.Lead_ReferralInfo a
	INNER JOIN Cache_Agent b ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst + ' ' + b.Agentnamelast))
		AND b.IdWebsite = 258
	INNER JOIN Cache_ParentAccounts e ON b.IdAccount = e.IdAccount
		AND e.IdWebsite = 258
	INNER JOIN Lead_ReferralStatuses c ON a.[Status] = CAST(c.IdStatus AS VARCHAR)
	WHERE a.Active = 1
		AND a.DATE >= @StartDate
		AND a.DATE <= @EndDate
		AND a.STATUS = ISNULL(@IdLeadReferralStatus, a.STATUS)
		AND 1 = CASE 
			WHEN @IdLeadReferralOffice IS NULL
				THEN 1
			WHEN b.IdAccount = @IdAccount1
				THEN 1
			ELSE 0
			END
		AND a.STATUS = cast(3 AS VARCHAR)
	GROUP BY e.IdAccount
		,e.OfficeName
		,Category

	SELECT a.Office
		,a.Category
		,a.LeadCount AS 'Number of leads'
		,cast(((CONVERT(DECIMAL(4, 2), ISNULL(b.LeadCountClosed, 0)) * 100) / @AllLeads) AS DECIMAL(7, 3)) AS Closed
		,cast(((CONVERT(DECIMAL, ISNULL(c.LeadCountLeased, 0)) * 100) / @AllLeads) AS DECIMAL(7, 3)) AS Leased
	FROM #LeadCount a
	LEFT JOIN #LeadCountClosed b ON a.IdAccount = b.IdAccount
		AND a.Category = b.Category
	LEFT JOIN #LeadCountLeased c ON a.IdAccount = c.IdAccount
		AND a.Category = c.Category
END
GO

GRANT EXEC
	ON usp_Report_Spreadsheet_OfficeStats
	TO CRM