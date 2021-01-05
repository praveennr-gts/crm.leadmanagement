SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_Spreadsheet_ReferralSource] @IdAccountGroup int,
	@IdAccount int,
	@IdAppUserContext int,
	@StartDate datetime,
	@EndDate datetime,
	@IdLeadReferralCategory varchar(100) = NULL,
	@IdLeadReferralSource varchar(100) = NULL,
	@IdLeadReferralStatus varchar(100) = NULL

AS
BEGIN


	SELECT
		Date,
		ReferralSource,
		Category,
		c.Name as 'Status',
		b.Agentnamefirst + ' ' + b.Agentnamelast AS Agent,
		e.OfficeName as Office	 INTO #Results
	FROM Lead_ReferralInfo a
	INNER JOIN Cache_Agent b ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst + ' ' + b.Agentnamelast)) AND b.IdWebsite = 258
	LEFT JOIN Cache_ParentAccounts e ON b.IdAccount = e.IdAccount AND e.IdWebsite = 258
	LEFT JOIN Lead_ReferralStatuses c ON a.[Status] = CAST(c.IdStatus AS VARCHAR)
	LEFT JOIN Lead_ReferralCategory lr ON a.Category=lr.Name
	LEFT JOIN Lead_ReferralSources lrs ON a.ReferralSource=lrs.Name
			
	WHERE a.Active=1
	AND CONVERT(VARCHAR(10),a.DATE,121) >= CONVERT(VARCHAR(10),@StartDate,121)
	AND CONVERT(VARCHAR(10),a.DATE,121) <= CONVERT(VARCHAR(10),@EndDate,121)
	AND lr.IdCategory=ISNULL(@IdLeadReferralCategory,lr.IdCategory)
	AND lrs.IdSource=ISNULL(@IdLeadReferralSource,lrs.IdSource)
	AND a.Status=ISNULL(@IdLeadReferralStatus,a.Status)
	ORDER BY Date desc

	Select Category,ReferralSource as 'Referral Source',Status,Agent,Office FROM #Results
	

END

GO

GRANT EXEC
	ON [dbo].usp_Report_Spreadsheet_ReferralSource
	TO [crm]
