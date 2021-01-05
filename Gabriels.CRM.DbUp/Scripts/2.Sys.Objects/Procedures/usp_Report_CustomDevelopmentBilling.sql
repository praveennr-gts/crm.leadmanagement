SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_CustomDevelopmentBilling] --434,435,1,'1/1/2018','11/1/2018'
	@IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	------------CLEAN DATES--------------------------------------------------------------------
	--IF @StartDate = @EndDate
	--BEGIN
	SET @EndDate = DATEADD(DD, 1, @EndDate)

	--END	
	------------MOVE THE DATA's TO TEMP TABLE--------------------------------------------------------------------		
	SELECT *
	INTO #TEMP1
	FROM (
		SELECT DISTINCT IdWebsite
			,websitename
		FROM crm.dbo.vw_Admin_Website
		) dd

	-----------------GET THE FINAL OUTPUT----------------------------------------------------------------------
	SELECT b.websitename AS [Customer Name]
		,[Site ID] = '<center>' + CONVERT(VARCHAR, a.[IdWebsite]) + '</center>'
		,[Platform] = '<center>' + a.[Platform] + '</center>'
		,[Ticket ID] = '<center>' + CONVERT(VARCHAR, a.[TicketId]) + '</center>'
		,[Issue Type] = '<center>' + a.IssueType + '</center>'
		,a.[TicketSubject] AS [Summary]
		,
		--a.[Component],
		---[Created]='<center>'+CONVERT(VARCHAR,CAST(a.[TicketDateCreated] AS DATE))+'</center>',
		[Created] = '<center>' + CONVERT(VARCHAR(10), a.[TicketDateCreated], 101) + '</center>'
		,
		---CONVERT(VARCHAR(10), a.[TicketDateCreated], 101)
		--CONVERT(VARCHAR,a.[BillingLoggedDate]) As BillingLoggedDate,
		Approved = '<center>' + CONVERT(VARCHAR(10), a.ApprovedOn, 101) + '</center>'
		,WorkTime AS 'Work Time'
		,[Billable Fee] = '<center>' + ISNULL(a.[BillableAmount], 'Waived') + '</td>'
		,CASE 
			WHEN [IsInvoiced] = 'Y'
				THEN '<button class="btn btn-green" disabled>Invoiced</button>'
			ELSE '<button style="display:none;" class="btn btn-green btn-reportActionComplete" disabled>Invoiced</button>' + '<button data-action="MarkAsInvoiced" data-id="' + a.[TicketId] + '" class="btn btn-primary btn-reportAction">Mark as Invoiced</button>'
			END AS [Invoice Status]
	FROM Cache_BillableItems a
	LEFT JOIN #TEMP1 b ON a.IdWebsite = b.IdWebsite
	LEFT JOIN Log_InvoicedBillableItem c ON a.[TicketId] = c.[TicketId]
	WHERE a.[TicketDateCreated] >= @StartDate
		AND a.[TicketDateCreated] < @EndDate
	ORDER BY CASE 
			WHEN [IsInvoiced] = 'Y'
				THEN 2
			ELSE 1
			END
		,b.websitename
END
GO

GRANT EXEC
	ON [usp_Report_CustomDevelopmentBilling]
	TO CRM