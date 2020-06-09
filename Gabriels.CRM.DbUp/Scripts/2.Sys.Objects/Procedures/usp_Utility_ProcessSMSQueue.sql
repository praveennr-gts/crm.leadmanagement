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
	SELECT TOP (@NoOfRecords) [IdQueueSMS]
		,[IdAccountGroup]
		,[IdAccount]
		,[ToPhoneNumber]
		,[Body]
		,[Attachments]
		,[ProcessStatus]
		,[IdContact]
		,[IdAppUser]
		,[DateCreated]
	FROM [dbo].[Queue_SMS]
	WHERE ProcessStatus = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessSMSQueue
	TO [crm]