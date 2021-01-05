SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetCompanyStats] --10,948,'','2012-02-01','2018-09-20'
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate DATETIME,
	@EndDate DATETIME
AS
BEGIN

	CREATE TABLE #TEMP([Number Of Leads] INT, ClosedStatus INT , LeasedStatus INT,  PercentageOfClosed Decimal(20,3), PercentageOfLeased Decimal(20,3))
	
	INSERT INTO #TEMP ([Number Of Leads],ClosedStatus,LeasedStatus)
	SELECT COUNT(*),SUM(CASE WHEN ([Status] = '1' OR [Status] = 'Closed')  THEN 1 ELSE 0 END),SUM(CASE WHEN ([Status] = '3' OR [Status] = 'Leased') THEN 1 ELSE 0 END)
	FROM Lead_ReferralInfo a
	WHERE CONVERT(VARCHAR(10),a.[Date],121) >= CONVERT(VARCHAR(10),@StartDate,121)
	AND CONVERT(VARCHAR(10),a.[Date],121) <= CONVERT(VARCHAR(10),@EndDate,121)
	AND a.Active = 1
	
	
	Update #TEMP SET PercentageOfClosed = cast(((CONVERT(decimal(20,3),ISNULL(ClosedStatus,0))*100)/[Number Of Leads]) as decimal(20,3))
	
	Update #TEMP SET PercentageOfLeased = cast(((CONVERT(decimal(20,3),ISNULL(LeasedStatus,0))*100)/[Number Of Leads]) as decimal(20,3))

	
	SELECT 
		[Number Of Leads],
		CAST(PercentageOfClosed as VARCHAR)+'%'  as Closed,
		CAST(PercentageOfLeased as VARCHAR)+'%'  as Leased
	FROM #TEMP	
	

END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetCompanyStats
	TO [crm]
