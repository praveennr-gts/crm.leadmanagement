SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_LogUnsubscribedContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_LogUnsubscribedContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_LogUnsubscribedContact] @IdContact INT
	,@IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAgent VARCHAR(50)
		,@Email VARCHAR(100)
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAgent = IdAgent
	FROM Contact WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	SELECT @Email = Email
	FROM dbo.ContactEmails WITH (NOLOCK)
	WHERE IdContact = @IdContact
		AND [Primary] = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_UnsubscribedEmails
			WHERE IdWebsite = @IdWebsite
				AND Email = @Email
				AND ISNULL(IdAgent, '') = ISNULL(@IdAgent, '')
			)
		UPDATE Configuration_UnsubscribedEmails
		SET DateCreated = GETDATE()
			,[Source] = 'Manually'
		WHERE IdWebsite = @IdWebsite
			AND Email = @Email
			AND ISNULL(IdAgent, '') = ISNULL(@IdAgent, '')
	ELSE
		INSERT INTO dbo.Configuration_UnsubscribedEmails (
			IdWebsite
			,Email
			,DateCreated
			,IdAgent
			,[Source]
			)
		SELECT @IdWebsite
			,@Email
			,GETDATE()
			,ISNULL(@IdAgent, '')
			,'Manually'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_LogUnsubscribedContact
	TO [crm]