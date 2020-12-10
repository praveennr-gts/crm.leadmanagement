SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_ProcessSMSNotificationQueue]
AS
BEGIN
	SELECT IdSMSNotification
		,IdNotificationType
		,QS.IdAccountGroup
		,dbo.udf_CRM_GetPrimaryAccount(QS.IdAccountGroup, QS.IdAccount) AS IdAccount
		,ToPhoneNumbers
		,Body
		,Attachments
		,ProcessStatus
	FROM dbo.Queue_SMSNotification QS
	INNER JOIN Configuration_TwilioSMSService CT ON QS.IdAccountGroup = CT.IdAccountGroup
		AND CT.Active = 'Y'
	WHERE QS.ProcessStatus = 0
		AND QS.IdAccountGroup = CT.IdAccountGroup
		AND (
			CT.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](QS.IdAccountGroup, QS.IdAccount)
			OR CT.IdAccount = 0
			)
		AND ToPhoneNumbers NOT LIKE '%http%'
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessSMSNotificationQueue
	TO [crm]