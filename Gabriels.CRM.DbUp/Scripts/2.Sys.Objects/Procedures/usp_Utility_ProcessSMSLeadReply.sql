SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessSMSLeadReply') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessSMSLeadReply
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessSMSLeadReply] @MessageSid VARCHAR(50)
	,@AccountSid VARCHAR(50)
	,@MessagingServiceSid VARCHAR(50)
	,@From VARCHAR(50)
	,@To VARCHAR(50)
	,@Body VARCHAR(MAX)
	,@IdAccount INT
	,@IdAccountGroup INT
AS
BEGIN
	DECLARE @IdLead INT
		,@IdContact INT
		,@IdAppUser INT
		,@UserEmail VARCHAR(500)
		,@ContactName VARCHAR(500)
		,@IdQueueSMS INT

	SELECT @IdQueueSMS = MAX(IdQueueSMS)
	FROM Queue_SMS
	WHERE @From LIKE '%' + ToPhoneNumber + '%'
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND IdAccountGroup = @IdAccountGroup

	SELECT @IdContact = IdContact
		,@IdAppUser = IdAppUser
	FROM Queue_SMS
	WHERE @From LIKE '%' + ToPhoneNumber + '%'
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND IdAccountGroup = @IdAccountGroup
		AND IdQueueSMS = @IdQueueSMS

	SELECT @UserEmail = CASE 
			WHEN ISNULL(ContactEmail, '') = ''
				THEN Email
			ELSE ContactEmail
			END
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT @ContactName = ISNULL(A.Firstname, '') + ' ' + ISNULL(A.LastName, '')
		,@IdLead = B.IdLead
	FROM Contact A
	LEFT JOIN Lead B ON A.IdContact = B.IdContact
	WHERE A.IdContact = @IdContact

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
		,1023
		,''
		,''
		,GETDATE()
		,'[SMS Reply] --' + @Body
		,@IdContact
		,NULL
		)

	INSERT INTO [dbo].[Queue_Email] (
		[FromAddress]
		,[ReplyToAddress]
		,[ToAddress]
		,[CCAddress]
		,[BCCAddress]
		,[Subject]
		,[Body]
		,[Headers]
		,[Attachments]
		,[DateCreated]
		,[IdSMTPConfig]
		,[IdCampaignEmail]
		)
	VALUES (
		'Xcelerate CRM <crm@gabriels.net>'
		,''
		,@UserEmail
		,''
		,'praveen@gabriels.net'
		,ISNULL(@ContactName, '') + ' replied to your SMS!'
		,'<h6>' + ISNULL(@ContactName, '') + ' replied: </h6><blockquote>' + @Body + '</blockquote>'
		,''
		,NULL
		,GETDATE()
		,3
		,NULL
		)
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessSMSLeadReply
	TO [crm]