SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_WFP_NewInquiryAndPortfolio_Notification] @IdLead INT
	,@IdEmailtemplate INT
AS
BEGIN
	DECLARE @ContactName NVARCHAR(100)
		,@ContactEmail NVARCHAR(100)
		,@ContactPhone NVARCHAR(100)
		,@ContactDetailPageLink NVARCHAR(500)
		,@IdContact INT
		,@Body NVARCHAR(MAX)
		,@IdSMTPConfig INT = 0
		,@Title NVARCHAR(MAX)
		,@Message NVARCHAR(MAX)
		,@ToAddress NVARCHAR(300)
		,@MinId INT
		,@MaxId INT

	SELECT @IdContact = Idcontact
	FROM Lead a WITH (NOLOCK)
	WHERE IdLead = @IdLead

	SELECT @IdSMTPConfig = ISNULL(IdSMTPConfig, 0)
	FROM Configuration_CustomSMTP
	WHERE IdAccountGroup = 756
		AND Active = 'Y'

	SET @ContactDetailPageLink = 'https://wfp.crm.gabriels.net/ContactDetail/' + CAST(@IdContact AS NVARCHAR) + '?referer=contacts'

	SELECT @ContactName = ISNULL(a.FirstName + ' ' + a.LastName, '-')
		,@ContactEmail = ISNULL(b.Email, '-')
		,@ContactPhone = ISNULL(c.Phone, '-')
	FROM Contact a WITH (NOLOCK)
	LEFT JOIN ContactEmails b WITH (NOLOCK) ON a.Idcontact = b.IdContact
	LEFT JOIN ContactPhones c WITH (NOLOCK) ON a.Idcontact = c.IdContact
	WHERE a.Idcontact = @IdContact

	SET @Body = (
			SELECT BODY
			FROM EmailTemplate WITH (NOLOCK)
			WHERE IdEmailTemplate = @IdEmailtemplate
			)

	IF (@IdEmailtemplate = 84138)
	BEGIN

		SET @Body = REPLACE(@Body, '{{ContactName}}', @ContactName)
		SET @Body = REPLACE(@Body, '{{ContactEmail}}', @ContactEmail)
		SET @Body = REPLACE(@Body, '{{ContactPhone}}', @ContactPhone)
		SET @Body = REPLACE(@Body, '{ContactDetailPageLink}', @ContactDetailPageLink)
	END
	ELSE
	BEGIN

		;WITH CTE
		AS (
			SELECT IdLead
				,IdRecord
				,[Message]
				,ROW_NUMBER() OVER (
					PARTITION BY IdLead ORDER BY Datecreated DESC
					) RR
			FROM LeadRecordAssociation WITH (NOLOCK)
			WHERE IdLead = @IdLead
			)
		SELECT @Message = ISNULL(a.[Message], '-')
			,@Title = ISNULL(b.Title, '-')
		FROM CTE a
		LEFT JOIN RecordLookup b WITH (NOLOCK) ON a.IdRecord = b.IdRecord
		WHERE RR = 1

		SET @Body = REPLACE(@Body, '{{ContactName}}', @ContactName)
		SET @Body = REPLACE(@Body, '{{ContactEmail}}', @ContactEmail)
		SET @Body = REPLACE(@Body, '{{ContactPhone}}', @ContactPhone)
		SET @Body = REPLACE(@Body, '{ContactDetailPageLink}', @ContactDetailPageLink)
		SET @Body = REPLACE(@Body, '{{Address}}', @Title)
		SET @Body = REPLACE(@Body, '{{Description}}', @Message)
	END

	SET @MinId = 1
	SET @MaxId = (
			SELECT MAX(Id)
			FROM Configuration_ToAddress_Notification
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @ToAddress = (
				SELECT ToAddress
				FROM Configuration_ToAddress_Notification
				WHERE Id = @MinId
				)

		IF (ISNULL(@ToAddress, '') <> '')
		BEGIN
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
			SELECT 'Washington Fine Properties <communications@wfp.com>'
				,''
				,@ToAddress
				,''
				,'ragul@gabriels.net,ramkumar@gabriels.net'
				,'New Lead Received'
				,@Body
				,''
				,''
				,GETDATE()
				,@IdSMTPConfig
		END

		SET @MinId = @MinId + 1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_WFP_NewInquiryAndPortfolio_Notification
	TO [crm]