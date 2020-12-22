SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_ImplementationBillingReport_PendingInvoice] --434,435,'','2017-01-01', '2017-11-29'
	@IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	------------CLEAN DATES--------------------------------------------------------------------------------------
	SET @EndDate = DATEADD(DD, 1, @EndDate)

	------------MOVE THE DATA's TO TEMP TABLE--------------------------------------------------------------------	
	SELECT ISNULL(A.FirstName, '') + ' ' + ISNULL(A.LastName, '') AS Name
		,B.IdLead
		,B.IdWebsite
	INTO #TEMP1
	FROM CONTACT A
	INNER JOIN Lead B ON A.Idcontact = B.IdContact
	WHERE B.IdLead IN (
			SELECT IdLead
			FROM GTS_CustomerInfo
			WHERE Idlead IN (
					SELECT Idlead
					FROM dbo.Deal
					WHERE ClosingDate >= @StartDate
						AND ClosingDate < @EndDate
					)
			)

	-----------------GET THE FINAL OUTPUT--------------------------------------------------------------------------
	SELECT ISNULL(B.Name, '') AS Customer
		,CONVERT(VARCHAR(10), CAST(A.ClosingDate AS DATE)) AS [Date Closed]
		,CASE 
			WHEN AddressDisplay = 'Xcelerate'
				THEN ''
			ELSE AddressDisplay
			END AS [Affinity Implmentation]
		,CASE 
			WHEN AddressDisplay = 'Affinity'
				THEN ''
			ELSE AddressDisplay
			END AS [Xcelerate Implementation]
		,'<button style="display:none;" class="btn btn-green btn-reportActionComplete" disabled>Invoiced</button>' + '<button data-action="MarkAsBillingInvoiced" data-id="' + CONVERT(VARCHAR, A.[IdDeal]) + '" class="btn btn-primary btn-reportAction">Mark as Invoiced</button>' AS [Invoice Status]
	FROM dbo.Deal A WITH (NOLOCK)
	INNER JOIN #TEMP1 B ON A.Idlead = B.IdLead
	WHERE A.IdDeal NOT IN (
			SELECT IdDeal
			FROM dbo.Log_InvoicedDeal
			)
	ORDER BY B.Name
END
GO

GRANT EXEC
	ON [usp_Report_ImplementationBillingReport_PendingInvoice]
	TO CRM