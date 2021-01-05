SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_Spreadsheet_Category] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdLeadReferralCategory VARCHAR(100) = NULL
	,@IdLeadReferralStatus VARCHAR(100) = NULL
AS
BEGIN

	
	SELECT DATE
		,Category
		,c.NAME
		,b.Agentnamefirst + ' ' + b.Agentnamelast AS Agent
		,e.OfficeName AS Office
	INTO #Results
	FROM Lead_ReferralInfo a
	INNER JOIN Cache_Agent b ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst + ' ' + b.Agentnamelast))
		AND b.IdWebsite = 258
	LEFT JOIN Cache_ParentAccounts e ON b.IdAccount = e.IdAccount AND e.IdWebsite = 258
	LEFT JOIN Lead_ReferralStatuses c ON a.[Status] = CAST(c.IdStatus AS VARCHAR)
	LEFT JOIN Lead_ReferralCategory lr ON a.Category=lr.Name
	WHERE a.Active = 1
		AND CONVERT(VARCHAR(10),a.DATE,121) >= CONVERT(VARCHAR(10),@StartDate,121)
		AND CONVERT(VARCHAR(10),a.DATE,121) <= CONVERT(VARCHAR(10),@EndDate,121)
		AND lr.IdCategory = ISNULL(@IdLeadReferralCategory, lr.IdCategory)
		AND a.STATUS = ISNULL(@IdLeadReferralStatus, a.STATUS)
	ORDER BY DATE DESC

	SELECT Category
		,NAME as 'Status'
		,Agent
		,Office
	FROM #Results
END
GO

GRANT EXEC
	ON [dbo].usp_Report_Spreadsheet_Category
	TO [crm]



