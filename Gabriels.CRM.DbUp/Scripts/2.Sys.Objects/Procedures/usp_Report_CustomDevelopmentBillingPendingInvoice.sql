SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_CustomDevelopmentBillingPendingInvoice] --434,435,1,'1/1/2018','11/1/2018'
	@IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	------------CLEAN DATES--------------------------------------------------------------------
	--IF @StartDate = @EndDate
	---BEGIN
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
		[Created] = '<center>' + CONVERT(VARCHAR(10), a.[TicketDateCreated], 101) + '</center>'
		,
		--CONVERT(VARCHAR,a.[BillingLoggedDate]) As BillingLoggedDate,
		Approved = '<center>' + CONVERT(VARCHAR(10), a.ApprovedOn, 101) + '</center>'
		,WorkTime AS 'Work Time'
		,[Billable Fee] = '<center>' + ISNULL(a.[BillableAmount], 'Waived') + '</center>'
		,[Invoice Status] = '<button style="display:none;" class="btn btn-green btn-reportActionComplete" disabled>Invoiced</button>' + '<button data-action="MarkAsInvoiced" data-id="' + a.[TicketId] + '" class="btn btn-primary btn-reportAction">Mark as Invoiced</button>'
	FROM Cache_BillableItems a
	LEFT JOIN #TEMP1 b ON a.IdWebsite = b.IdWebsite
	WHERE a.ApprovedOn >= @StartDate
		AND a.ApprovedOn < @EndDate
		AND a.IssueType NOT LIKE '%Data Feed - Monthly Fee - MLS Feed%'
		AND a.IssueType NOT LIKE '%Data Feed - Monthly Fee - Reverse Feed%'
		AND a.[TicketId] NOT IN (
			SELECT TicketId
			FROM Log_InvoicedBillableItem
			)
	ORDER BY b.websitename
END
GO

GRANT EXEC
	ON [usp_Report_CustomDevelopmentBillingPendingInvoice]
	TO CRM
