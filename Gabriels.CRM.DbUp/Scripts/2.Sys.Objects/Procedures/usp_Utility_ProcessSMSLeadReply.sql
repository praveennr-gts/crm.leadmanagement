SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessSMSLeadReply') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessSMSLeadReply
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessSMSLeadReply]
	@MessageSid VARCHAR(50),
	@AccountSid VARCHAR(50),
	@MessagingServiceSid VARCHAR(50),
	@From VARCHAR(50),
	@To VARCHAR(50),
	@Body VARCHAR(MAX), 
    @IdAccount INT, 
    @IdAccountGroup INT
AS
BEGIN
	-- TRY TO MATCH @FROM, @IdAccount, @IdAccountGroup To Locate @IdLead, @IdAppUser from QUEUE_SMS
	-- Get ContactEmail from AppUser table
	-- Push Email Queue with Reply from Lead to ContactEmail.
	-- Append Lead Activity with @Body.
	-- New Lead Activity Type -- SMS Reply

	DECLARE @IdLead INT,
			@IdAppUser INT,
			@UserEmail VARCHAR(500),
			@ContactName VARCHAR(500),
			@IdQueueSMS INT

	SELECT @IdQueueSMS=MAX(IdQueueSMS) FROM Queue_SMS
	WHERE ToPhoneNumber = @From
	AND IdAccount = @IdAccount and IdAccountGroup = @IdAccountGroup

	SELECT @IdLead = IdLead, @IdAppUser = IdAppUser FROM Queue_SMS
	WHERE ToPhoneNumber = @From
	AND IdAccount = @IdAccount and IdAccountGroup = @IdAccountGroup AND IdQueueSMS=@IdQueueSMS

	SELECT @UserEmail = 
			CASE WHEN ISNULL(ContactEmail, '') = '' 
			THEN Email
			ELSE ContactEmail
			END
	FROM AppUser
	WHERE IdAppUser = @IdAppUser
	
	SELECT @ContactName = ISNULL(b.Firstname,'')+' '+ISNULL(b.LastName,'')
	FROM Lead a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE a.IdLead = @IdLead
		
	INSERT INTO [dbo].[LeadActivity]
           ([IdLead]
           ,[ActivityType]
           ,[IdAgent]
           ,[IdRecord]
           ,[DateCreated]
           ,[Comments]
           ,[IdContact]
           ,[IdCampaignEmail])
     VALUES
           (@IdLead
           ,1023
           ,''
           ,''
           ,GETDATE()
           ,'[SMS Reply] --' + @Body
           ,NULL
           ,NULL)

	INSERT INTO [dbo].[Queue_Email]
           ([FromAddress]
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
           ,[IdCampaignEmail])
     VALUES
           (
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
           ,NULL)
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessSMSLeadReply
	TO [crm]
