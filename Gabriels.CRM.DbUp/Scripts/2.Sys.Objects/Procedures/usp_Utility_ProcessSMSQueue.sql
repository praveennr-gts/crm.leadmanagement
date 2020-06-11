SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessSMSQueue') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessSMSQueue
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessSMSQueue] @NoOfRecords INT = 20
AS
BEGIN
	SELECT DISTINCT TOP (@NoOfRecords) QS.[IdQueueSMS]
	INTO #TMP_Queue_SMS
	FROM [dbo].Queue_SMS QS
	INNER JOIN Configuration_Feature CF ON QS.IdAccountGroup = CF.IdAccountGroup
	INNER JOIN Cache_ParentAccounts CP ON CF.IdAccountGroup = CP.IdAccountGroup
	LEFT JOIN Configuration_WebsitePrimaryAccount PA ON CP.IdWebsite = PA.IdWebsite
	WHERE QS.ProcessStatus = 0
		AND (
			CF.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](QS.IdAccountGroup, QS.IdAccount)
			OR (
				CF.IdAccount = 0
				AND PA.IdWebsite IS NULL
				)
			)
		AND dbo.udf_CRM_GetConfigurationInfoKeyValue(CF.Configuration, 'enableSendSMSToLead') = 'true'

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