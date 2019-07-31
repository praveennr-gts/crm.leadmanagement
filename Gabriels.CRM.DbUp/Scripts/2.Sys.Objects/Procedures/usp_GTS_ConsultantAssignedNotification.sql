SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_ConsultantAssignedNotification') IS NOT NULL
	DROP PROCEDURE usp_GTS_ConsultantAssignedNotification
GO

CREATE PROCEDURE [dbo].[usp_GTS_ConsultantAssignedNotification] @IdContact INT
	,@IdAppUserConsultant INT
AS
BEGIN
	DECLARE @ClientName VARCHAR(200)
		,@SalesAgentId VARCHAR(50)
		,@SalesAgentEmail VARCHAR(200)
		,@ConsultantEmail VARCHAR(200)
		,@ConsultantName VARCHAR(200)
		,@Body VARCHAR(MAX)
		,@CCAddress VARCHAR(200) = 'balas@GABRIELS.NET'

	SELECT @ClientName = ISNULL(Firstname,'')+' '+ISNULL(LastName,'')
		,@SalesAgentId = Idagent
	FROM Contact WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @SalesAgentEmail = AgentEmail
	FROM Cache_Agent WITH (NOLOCK)
	WHERE IdAgent = @SalesAgentId

	SELECT @ConsultantEmail = Email
		,@ConsultantName = FirstName + ' ' + LastName
	FROM Appuser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUserConsultant

	SET @CCAddress = @CCAddress + ',' + ISNULL(@SalesAgentEmail, '')
	SET @Body = '<html><Body>Hi ' + ISNULL(@ConsultantName, '') + '<br><br> You have been assigned a new customer: ' + @ClientName + '<br><br> Please <a href="http://gtscrm.gabriels.net/ContactDetail/' + convert(VARCHAR, @IdContact) + '">click here</a> to review their information.<br><br>Thank You.</Body></Html>'

	-----------------------------------------------------------------------------
	----Sending Email
	-----------------------------------------------------------------------------
	INSERT INTO dbo.Queue_Email (
		FromAddress
		,ToAddress
		,CCAddress
		,[Subject]
		,Body
		,DateCreated
		,IdSMTPConfig
		,IdCampaignEmail
		)
	SELECT FromAddress = 'xcelerate <crm@gabriels.net>'
		,ToAddress = @ConsultantEmail
		,CCAddress = @CCAddress
		,[Subject] = 'New Client is Assigned'
		,Body = @Body
		,DateCreated = GETDATE()
		,IdSMTPConfig = 0
		,IdCampaignEmail = NULL
END

GO

GRANT EXEC
	ON [dbo].usp_GTS_ConsultantAssignedNotification
	TO [crm]