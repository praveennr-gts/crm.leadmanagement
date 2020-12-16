SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_ImplementationBillingReport] --434, 435, '','2017-01-01','2017-11-20' 
	(
	@IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATE
	,@EndDate DATE
	)
AS
BEGIN
	------------CLEAN DATES-----------------------------------------------------------------------------------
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

	-----------------GET THE FINAL OUTPUT----------------------------------------------------------------------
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
		,CASE 
			WHEN C.[IsInvoiced] = 'Y'
				THEN '<button class="btn btn-green" disabled>Invoiced</button>'
			ELSE '<button style="display:none;" class="btn btn-green btn-reportActionComplete" disabled>Invoiced</button>' + '<button data-action="MarkAsBillingInvoiced" data-id="' + CONVERT(VARCHAR, A.IdDeal) + '" class="btn btn-primary btn-reportAction">Mark as Invoiced</button>'
			END AS [Invoice Status]
	FROM dbo.Deal A WITH (NOLOCK)
	INNER JOIN #TEMP1 B ON A.Idlead = B.IdLead
	LEFT JOIN dbo.Log_InvoicedDeal C WITH (NOLOCK) ON A.IdDeal = C.IdDeal
	ORDER BY CASE 
			WHEN C.[IsInvoiced] = 'Y'
				THEN 2
			ELSE 1
			END
		,B.Name
END
GO

GRANT EXEC
	ON [usp_Report_ImplementationBillingReport]
	TO CRM