SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_ProcessSMSQueue] @NoOfRecords INT = 20
AS
BEGIN
	SELECT DISTINCT TOP (@NoOfRecords) QS.[IdQueueSMS]
	INTO #TMP_Queue_SMS
	FROM [dbo].Queue_SMS QS WITH (NOLOCK)
	INNER JOIN Configuration_TwilioSMSService CT WITH (NOLOCK) ON QS.IdAccountGroup = CT.IdAccountGroup
		AND CT.Active = 'Y'
	WHERE QS.ProcessStatus = 0
		AND QS.IdAccountGroup = CT.IdAccountGroup
		AND (
			CT.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](QS.IdAccountGroup, QS.IdAccount)
			OR CT.IdAccount = 0
			)

	UPDATE QS
	SET ProcessStatus = 2
	FROM Queue_SMS QS
	INNER JOIN #TMP_Queue_SMS TQS ON QS.IdQueueSMS = TQS.IdQueueSMS

	SELECT QS.[IdQueueSMS]
		,QS.[IdAccountGroup]
		,QS.[IdAccount]
		,QS.[ToPhoneNumber]
		,QS.[Body]
		,QS.[Attachments]
		,QS.[ProcessStatus]
		,QS.[IdContact]
		,QS.[IdAppUser]
		,QS.[DateCreated]
	FROM [dbo].Queue_SMS QS
	INNER JOIN #TMP_Queue_SMS TQS ON QS.[IdQueueSMS] = TQS.[IdQueueSMS]
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessSMSQueue
	TO [crm]