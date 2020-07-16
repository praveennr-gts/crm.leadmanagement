SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessSyncGmailMessages') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessSyncGmailMessages
GO

CREATE PROCEDURE usp_Utility_ProcessSyncGmailMessages @GmailLastModifiedToken VARCHAR(500)
	,@GmailLastSyncTimeStamp DATETIME
	,@AuthenticationToken VARCHAR(500)
	,@GmailMessageTVP GmailMessageTVP READONLY
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdContact INT
		,@IdLead INT
		,@IdActivityType INT
		,@ActivityComments NVARCHAR(MAX)
		,@IdLeadActivity INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdRecord
	FROM AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SELECT @IdContact = a.IdContact
		,@IdLead = b.IdLead
		,@IdActivityType = d.IdActivityType
		,@ActivityComments = 'Subject: ' + d.Subject + '		Body: ' + d.MessageText
	FROM Contact a
	INNER JOIN Lead b ON a.IdContact = b.IdContact
	INNER JOIN ContactEmails c ON a.IdContact = c.IdContact
	INNER JOIN @GmailMessageTVP d ON d.ContactEmail = c.Email
		AND d.ContactName = a.FirstName + ' ' + a.LastName
	WHERE a.IdAgent = @IdAgent
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount

	IF ISNULL(@IdLead, 0) > 1
	BEGIN
		BEGIN TRANSACTION

		EXEC @IdLeadActivity = usp_CRM_AppendLeadActivity @IdLead = @IdLead
			,@IdLeadContact = @IdContact
			,@ActivityType = @IdActivityType
			,@Comments = @ActivityComments
			,@IdContact = @IdContact

		INSERT INTO GMailMessageLog (
			AuthenticationToken
			,IdActivity
			,Subject
			,Snippet
			,MessageHTML
			,MessageText
			,IdMessage
			,IdThread
			,LabelIds
			,HistoryId
			,DateCreated
			,MessageFrom
			,MessageTo
			,Attachments
			)
		SELECT @AuthenticationToken
			,@IdLeadActivity
			,Subject
			,Snippet
			,MessageHTML
			,MessageText
			,IdMessage
			,IdThread
			,LabelIds
			,HistoryId
			,DateCreated
			,MessageFrom
			,MessageTo
			,Attachments
		FROM @GmailMessageTVP

		EXEC usp_CRM_UpdateAppUser @GmailLastModifiedToken = @GmailLastModifiedToken
			,@GmailLastSyncTimeStamp = @GmailLastSyncTimeStamp
			,@AuthenticationToken = @AuthenticationToken
			,@GoogleSyncEnabled = 1

		COMMIT TRANSACTION
	END
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessSyncGmailMessages
	TO [crm]