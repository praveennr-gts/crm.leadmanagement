SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_GetBillingMLSInfo] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
AS
BEGIN
	SELECT SnapShotDate
		,WebsiteName CustomerName
		,IdWebsite
		,[MLS Name]
	FROM GTS_Billing_MLSInfo
	WHERE SnapShotDate = (
			SELECT MAX(SnapShotDate)
			FROM GTS_Billing_MLSInfo
			)
END
GO

GRANT EXEC
	ON [usp_Report_GetBillingMLSInfo]
	TO CRM