SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_UpdateSMSQueueStatus') IS NOT NULL
	DROP PROCEDURE usp_Utility_UpdateSMSQueueStatus
GO

CREATE PROCEDURE [dbo].[usp_Utility_UpdateSMSQueueStatus]
	@IdQueueSMS INT
	,@ProcessStatus INT
AS
BEGIN
	UPDATE [dbo].[Queue_SMS]
	SET ProcessStatus = @ProcessStatus
	WHERE IdQueueSMS = @IdQueueSMS

	DECLARE @IdLead INT
	DECLARE @IdContact INT
	DECLARE @Body VARCHAR(MAX)
	DECLARE @IdAppUser INT
	DECLARE @IdAgent VARCHAR(50)

	SELECT @IdContact = IdContact
		,@Body = Body
		,@IdAppUser = IdAppUser
	FROM Queue_SMS
	WHERE IdQueueSMS = @IdQueueSMS

	SELECT @IdLead = IdLead
	FROM Lead
	WHERE IdContact = @IdContact

	SELECT @IdAgent = CASE 
			WHEN RecordType = 3
				THEN ''
			ELSE IdAgent
			END
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	IF @ProcessStatus = - 1
	BEGIN
		-- "--' as line break in lead activity comments
		INSERT INTO [dbo].[LeadActivity] (
			[IdLead]
			,[ActivityType]
			,[IdAgent]
			,[IdRecord]
			,[DateCreated]
			,[Comments]
			,[IdContact]
			,[IdCampaignEmail]
			)
		VALUES (
			@IdLead
			,23 -- Hardcode Value for SMS 
			,@IdAgent
			,''
			,GETDATE()
			,'[SMS FAILED]--' + @Body
			,@IdContact
			,NULL
			)
	END

	IF @ProcessStatus = 1
	BEGIN
		INSERT INTO [dbo].[LeadActivity] (
			[IdLead]
			,[ActivityType]
			,[IdAgent]
			,[IdRecord]
			,[DateCreated]
			,[Comments]
			,[IdContact]
			,[IdCampaignEmail]
			)
		VALUES (
			@IdLead
			,23 -- Hardcode Value for SMS 
			,@IdAgent
			,''
			,GETDATE()
			,'[SMS SUCCEEDED]--' + @Body
			,@IdContact
			,NULL
			)
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_UpdateSMSQueueStatus
	TO [crm]