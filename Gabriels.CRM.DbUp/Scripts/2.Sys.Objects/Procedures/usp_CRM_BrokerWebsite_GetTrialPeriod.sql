SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_GetTrialPeriod] @IdAppUser INT
AS
BEGIN
	SELECT IdAppUser
		,TrialStartDate
		,TrialEndDate
		,CASE 
			WHEN (CONVERT(VARCHAR(10), GETDATE(), 121) <= CONVERT(VARCHAR(10), TrialEndDate, 121))
				THEN 1
			ELSE 0
			END AS IsClientInTrialPeriod
		,IsPaymentCompleted
	FROM BrokerWebsite_TrialPeriod
	WHERE IdAppuser = @IdAppUser
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_GetTrialPeriod
	TO [crm]