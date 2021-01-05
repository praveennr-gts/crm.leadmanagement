SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetBillingMLSChange] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
AS
BEGIN
	SELECT SnapShotDate
		,WebsiteName CustomerName
		,IdWebsite
		,[Status]
		,[MLSName]
	FROM GTS_Billing_MLSChange
	WHERE SnapShotDate = (
			SELECT MAX(SnapShotDate)
			FROM GTS_Billing_MLSChange
			)
END
GO

GRANT EXEC
	ON [usp_Report_GetBillingMLSChange]
	TO CRM