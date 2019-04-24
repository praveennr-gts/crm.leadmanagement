SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ProcessDailyQuickLookEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_ProcessDailyQuickLookEmail
GO

CREATE PROCEDURE usp_CRM_ProcessDailyQuickLookEmail @IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @EmailSubject VARCHAR(500) = 'Daily Quick Look Email'
		,@EmailBody VARCHAR(MAX) = 'Test'
		,@IdSMTPConfig INT = 0
		,@FromAddress VARCHAR(200) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @EmailBody = Body
	FROM DailyQuickLookEmailBody
	WHERE convert(DATE, getdate()) = Convert(DATE, DateAdded)

	SELECT @IdSMTPConfig = IdSMTPConfig
	FROM Configuration_CustomSMTP
	WHERE IdAccountGroup = 526

	INSERT INTO Queue_Email (
		FromAddress
		,ReplyToAddress
		,ToAddress
		,CCAddress
		,BCCAddress
		,[Subject]
		,Body
		,Headers
		,Attachments
		,DateCreated
		,IdSMTPConfig
		)
	SELECT @FromAddress
		,''
		,AgentEmail
		,''
		,''
		,@EmailSubject
		,@EmailBody
		,''
		,''
		,GETDATE()
		,@IdSMTPConfig
	FROM Cache_Agent a
	INNER JOIN AppUser b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
		AND a.IdAgent = b.IdRecord
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdWebsite = @IdWebsite
		AND a.IdAccount IN (
			SELECT IdAccount
			FROM Cache_ParentAccounts
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdParentAccount = @IdAccount
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ProcessDailyQuickLookEmail
	TO [crm]