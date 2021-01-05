SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_Spreadsheet_SalesSummary] ---10,948,3,'09/21/2018','09/24/2018',NULL,'1'
@IdAccountGroup int,
	@IdAccount int,
	@IdAppUserContext int,
	@StartDate datetime,
	@EndDate datetime,
	@IdLeadReferralStatus varchar(100) = NULL,
	@IdLeadReferralCategory varchar(100) = NULL

AS
BEGIN


	Declare @TotalSales INT

	
	Select @TotalSales=Count(a.Idlead)
	FROM dbo.Lead_ReferralInfo a
		INNER JOIN Cache_Agent b ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst + ' ' + b.Agentnamelast)) AND b.IdWebsite = 258
		INNER JOIN Cache_ParentAccounts e ON b.IdAccount = e.IdAccount AND e.IdWebsite = 258
		INNER JOIN Lead_ReferralStatuses c ON a.[Status] = CAST(c.IdStatus AS VARCHAR)
		INNER JOIN Lead_ReferralCategory lr ON a.Category=lr.Name
	WHERE a.Active=1 
	AND CONVERT(VARCHAR(10),a.Date,121)>=CONVERT(VARCHAR(10),@StartDate,121)
	AND CONVERT(VARCHAR(10),a.Date,121)<=CONVERT(VARCHAR(10),@EndDate,121)
	AND a.Status=ISNULL(@IdLeadReferralStatus,a.Status)
	AND lr.IdCategory=ISNULL(@IdLeadReferralCategory,lr.IdCategory)
	AND a.Status=cast (1 as varchar)

			---select  @TotalSales

	SELECT Category,
	c.Name as 'Status',
	b.IdAgent,
	b.Agentnamefirst + ' ' + b.Agentnamelast AS Agent,
		e.OfficeName as Office,	
		Count(*) as SaleCount INTO #SalesTotal
	FROM dbo.Lead_ReferralInfo a
		INNER JOIN Cache_Agent b ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst + ' ' + b.Agentnamelast)) AND b.IdWebsite = 258
		INNER JOIN Cache_ParentAccounts e ON b.IdAccount = e.IdAccount AND e.IdWebsite = 258
		INNER JOIN Lead_ReferralStatuses c ON a.[Status] = CAST(c.IdStatus AS VARCHAR)
		INNER JOIN Lead_ReferralCategory lr ON a.Category=lr.Name
	WHERE a.Active=1
	AND CONVERT(VARCHAR(10),a.Date,121)>=CONVERT(VARCHAR(10),@StartDate,121)
	AND CONVERT(VARCHAR(10),a.Date,121)<=CONVERT(VARCHAR(10),@EndDate,121)
	AND a.Status=ISNULL(@IdLeadReferralStatus,a.Status)
	AND lr.IdCategory=ISNULL(@IdLeadReferralCategory,lr.IdCategory)
	AND a.Status=cast (1 as varchar)
	Group BY Category,c.Name,b.IdAgent,b.Agentnamefirst + ' ' + b.Agentnamelast,OfficeName

	---select * from #SalesTotal
	 
	Select Category,Status,Agent,Office,ISNULL(SaleCount,0) as 'Agent''s Sales'
	---cast(((CONVERT(decimal(4,2),ISNULL(SaleCount,0))*100)/@TotalSales) as decimal(8,3)) as 'Agent''s Sales'
	from #SalesTotal

	

END
GO

GRANT EXEC
	ON [dbo].usp_Report_Spreadsheet_SalesSummary
	TO [crm]
