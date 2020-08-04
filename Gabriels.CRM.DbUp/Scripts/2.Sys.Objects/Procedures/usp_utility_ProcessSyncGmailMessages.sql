SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_utility_ProcessSyncGmailMessages') IS NOT NULL
	DROP PROCEDURE usp_utility_ProcessSyncGmailMessages
GO

CREATE PROCEDURE [dbo].[usp_utility_ProcessSyncGmailMessages] @GmailLastModifiedToken VARCHAR(500)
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
		,@Min INT = 1
		,@Max INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdRecord
	FROM AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	DECLARE @GmailMessage TABLE (
		Id INT Identity(1, 1)
		,[ContactEmail] [varchar](200) NULL
		,[ContactName] [varchar](200) NULL
		,[IdActivityType] [int] NULL
		,[Subject] [varchar](200) NULL
		,[Snippet] [varchar](500) NULL
		,[MessageHTML] [nvarchar](max) NULL
		,[MessageText] [nvarchar](max) NULL
		,[IdMessage] [varchar](150) NULL
		,[IdThread] [varchar](150) NULL
		,[LabelIds] [varchar](500) NULL
		,[HistoryId] [int] NULL
		,[DateCreated] [datetime] NULL
		,[MessageFrom] [varchar](200) NULL
		,[MessageTo] [varchar](500) NULL
		,[Attachments] [nvarchar](max) NULL
		)

	INSERT INTO @GmailMessage
	SELECT *
	FROM @GmailMessageTVP

	SELECT *
	FROM @GmailMessage

	SELECT @Max = Max(Id)
	FROM @GmailMessage

	BEGIN TRANSACTION

	WHILE @Min <= @Max
	BEGIN
		SELECT @IdContact = a.IdContact
			,@IdLead = b.IdLead
			,@IdActivityType = d.IdActivityType
			,@ActivityComments = 'Subject: ' + d.Subject + '		Body: ' + d.MessageText
		FROM Contact a
		INNER JOIN Lead b ON a.IdContact = b.IdContact
		INNER JOIN ContactEmails c ON a.IdContact = c.IdContact
		INNER JOIN @GmailMessage d ON d.ContactEmail = c.Email
		WHERE a.IdAgent = @IdAgent
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.IdAccount = @IdAccount
			AND d.Id = @Min

		IF ISNULL(@IdLead, 0) > 1
		BEGIN
			EXEC @IdLeadActivity = usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = @IdActivityType
				,@Comments = @ActivityComments
				,@IdContact = @IdContact
				,@IdAgent = @IdAgent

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
			FROM @GmailMessage
			WHERE Id = @Min
		END

		SET @Min = @Min + 1
		SET @IdLead = NULL
	END

	EXEC usp_CRM_UpdateAppUser @GmailLastModifiedToken = @GmailLastModifiedToken
		,@GmailLastSyncTimeStamp = @GmailLastSyncTimeStamp
		,@AuthenticationToken = @AuthenticationToken
		,@GoogleSyncEnabled = 1

	COMMIT TRANSACTION
END

GO

GRANT EXEC
	ON [dbo].usp_utility_ProcessSyncGmailMessages
	TO [crm]

