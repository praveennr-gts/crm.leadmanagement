SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_LogBouncedCampaignEmail] @IdMessage VARCHAR(200)
	,@BounceDetail VARCHAR(MAX)
	,@BounceType VARCHAR(200) = ''
	,@BounceDestination VARCHAR(200) = ''
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @IdContact INT
		,@Email VARCHAR(200)

	SELECT @IdContact = CE.IdContact
	FROM CampaignEmail CE WITH (NOLOCK)
	INNER JOIN Contact C ON CE.IdContact = C.IdContact
	WHERE CE.IdMessage = @IdMessage
		AND C.Active = 1

	IF @IdContact IS NOT NULL
	BEGIN
		UPDATE CampaignEmail
		WITH (ROWLOCK)

		SET ValidationStatus = - 100 --Bounced
		WHERE IdMessage = @IdMessage

		UPDATE Contact
		WITH (ROWLOCK)

		SET SubscribedToEmails = 0
		WHERE IdContact = @IdContact
			AND @BounceType <> 'Undetermined'

		INSERT INTO [Log_SESBounce] (
			[IdMessage]
			,[BounceDetail]
			,[BounceType]
			,[BounceDestination]
			,[DateCreated]
			)
		VALUES (
			@IdMessage
			,@BounceDetail
			,@BounceType
			,@BounceDestination
			,GETDATE()
			)

		IF EXISTS (
				SELECT 1
				FROM dbo.Contact WITH (NOLOCK)
				WHERE IdAccountGroup = 10
					AND IdAccount = 83246
					AND IdContact = @IdContact
					AND @BounceType <> 'Undetermined'
				)
		BEGIN
			SELECT @Email = ce.Email
			FROM dbo.Contact a
			LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
				AND ce.[Primary] = 1
			WHERE a.IdContact = @IdContact

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM Configuration_UnsubscribedEmails
					WHERE IdWebsite = 561
						AND Email = @Email
						AND ISNULL(IdAgent, '') = ''
					)
				INSERT INTO Configuration_UnsubscribedEmails (
					IdWebsite
					,Email
					,DateCreated
					,IdAgent
					,Source
					)
				SELECT 561
					,@Email
					,getdate()
					,''
					,'Bounced'
		END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_LogBouncedCampaignEmail
	TO [crm]