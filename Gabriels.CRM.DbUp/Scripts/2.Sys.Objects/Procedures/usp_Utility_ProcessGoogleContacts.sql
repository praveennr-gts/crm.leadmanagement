SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_ProcessGoogleContacts] @SyncContacts SyncGoogleContactDataTVP READONLY
	,@IdAppUser INT
AS
BEGIN
	DECLARE @Message VARCHAR(MAX)
		,@GoogleSyncContactsLastSyncTimeStamp DATETIME
		,@IdAgent VARCHAR(50)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdWebsite INT
		,@IdContactType INT

	SET NOCOUNT ON;

	BEGIN TRANSACTION ProcessGoogleContacts;

	BEGIN TRY
		SELECT @IdAgent = IdAgent
			,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
			,@IdAccountGroup = IdAccountGroup
		FROM dbo.vw_AppUser_AppUserContexts
		WHERE IdAppUser = @IdAppUser
			AND DefaultContext = 1

		SELECT @IdWebsite = IdWebsite
		FROM Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		IF EXISTS (
				SELECT TOP 1 1
				FROM Configuration_Website_ContactTypes
				WHERE IdWebsite = @IdWebsite
					AND Name = 'Undefined'
				)
		BEGIN
			SELECT @IdContactType = IdContactType
			FROM Configuration_Website_ContactTypes
			WHERE IdWebsite = @IdWebsite
				AND Name = 'Undefined'
		END
		ELSE
		BEGIN
			SELECT @IdContactType = IdContactType
			FROM Configuration_Website_ContactTypes
			WHERE IdWebsite = 0
				AND Name = 'Undefined'
		END

		DECLARE @SyncGoogleContacts AS TABLE (
			Action VARCHAR(20)
			,ExternalSyncId VARCHAR(200)
			,DateModified DATETIME
			,Email VARCHAR(200)
			,Phone VARCHAR(100)
			,Name VARCHAR(100)
			,IdContact INT
			,MatchedIdContact INT
			,ContactDateModified DATETIME
			)
		DECLARE @SyncGoogleContactsInserted AS TABLE (
			IdContact INT
			,ExternalSyncId VARCHAR(200)
			)

		SELECT @GoogleSyncContactsLastSyncTimeStamp = GoogleSyncContactsLastSyncTimeStamp
		FROM AppUser_GoogleSync
		WHERE IdAppUser = @IdAppUser

		INSERT INTO @SyncGoogleContacts (
			Action
			,ExternalSyncId
			,DateModified
			,Email
			,Phone
			,Name
			,IdContact
			,MatchedIdContact
			,ContactDateModified
			)
		SELECT c.Action
			,c.ExternalSyncId
			,c.DateModified
			,c.Email
			,c.Phone
			,c.Name
			,c.IdContact
			,a.IdContact
			,a.DateCreated
		FROM dbo.Contact a
		INNER JOIN Contact_ExternalSync b ON a.IdContact = b.IdContact
		INNER JOIN @SyncContacts c ON b.ExternalSyncId = c.ExternalSyncId
			OR b.IdContact = c.IdContact
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND a.IdAgent = @IdAgent
			AND a.Active = 1
			AND b.SyncProviderType = 2

		INSERT INTO @SyncGoogleContacts (
			Action
			,ExternalSyncId
			,DateModified
			,Email
			,Phone
			,Name
			,IdContact
			,MatchedIdContact
			,ContactDateModified
			)
		SELECT c.Action
			,c.ExternalSyncId
			,c.DateModified
			,c.Email
			,c.Phone
			,c.Name
			,c.IdContact
			,NULL
			,NULL
		FROM @SyncContacts c
		LEFT JOIN @SyncGoogleContacts d ON c.ExternalSyncId = d.ExternalSyncId
		WHERE d.ExternalSyncId IS NULL

		INSERT INTO ContactChangeLogs (
			IdContact
			,Action
			,IsProcessed
			,Source
			,DateCreated
			)
		SELECT MatchedIdContact
			,'delete'
			,0
			,'Google Sync Delete'
			,Getdate()
		FROM @SyncGoogleContacts
		WHERE [Action] = 'Delete'

		UPDATE a
		SET a.FirstName = left(b.Name, len(b.Name) - CHARINDEX(' ', REVERSE(b.Name)))
			,a.LastName = substring(b.Name, len(b.Name) - CHARINDEX(' ', REVERSE(b.Name)) + 2, len(b.Name))
			,a.DateModified = ISNULL(@GoogleSyncContactsLastSyncTimeStamp, GetDate())
		FROM Contact a
		INNER JOIN @SyncGoogleContacts b ON a.IdContact = b.MatchedIdContact
		WHERE b.Action = 'AddUpdate'
			AND ISNULL(@GoogleSyncContactsLastSyncTimeStamp, Getdate()) > a.DateModified
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.IdAgent = @IdAgent
			AND a.Active = 1

		UPDATE ce
		SET ce.Email = b.Email
		FROM ContactEmails ce
		INNER JOIN Contact a ON ce.IdContact = a.IdContact
		INNER JOIN @SyncGoogleContacts b ON a.IdContact = b.MatchedIdContact
		WHERE b.Action = 'AddUpdate'
			AND ISNULL(@GoogleSyncContactsLastSyncTimeStamp, Getdate()) > a.DateModified
			AND [Primary] = 1
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.IdAgent = @IdAgent
			AND a.Active = 1

		UPDATE cp
		SET cp.Phone = b.Phone
		FROM Contactphones cp
		INNER JOIN Contact a ON cp.IdContact = a.IdContact
		INNER JOIN @SyncGoogleContacts b ON a.IdContact = b.MatchedIdContact
		WHERE b.Action = 'AddUpdate'
			AND @GoogleSyncContactsLastSyncTimeStamp > a.DateModified
			AND [Primary] = 1
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.IdAgent = @IdAgent
			AND a.Active = 1

		UPDATE ces
		SET ces.ExternalSyncId = ISNULL(b.ExternalSyncId, ces.ExternalSyncId)
		FROM Contact_ExternalSync ces
		INNER JOIN Contact a ON ces.IdContact = a.IdContact
		INNER JOIN @SyncGoogleContacts b ON a.IdContact = b.MatchedIdContact
		WHERE b.Action = 'AddUpdate'
			AND @GoogleSyncContactsLastSyncTimeStamp > a.DateModified
			AND SyncProviderType = 2
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.IdAgent = @IdAgent
			AND a.Active = 1

		UPDATE CT
		SET CT.IdContactType = @IdContactType
		FROM ContactTypes CT
		INNER JOIN Contact a ON CT.IdContact = a.IdContact
		INNER JOIN @SyncGoogleContacts b ON a.IdContact = b.MatchedIdContact
		WHERE b.Action = 'AddUpdate'
			AND @GoogleSyncContactsLastSyncTimeStamp > a.DateModified
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.IdAgent = @IdAgent
			AND a.Active = 1

		INSERT INTO ContactChangeLogs (
			IdContact
			,Action
			,IsProcessed
			,Source
			,DateCreated
			)
		SELECT a.IdContact
			,'Update'
			,0
			,'Google Sync Update'
			,Getdate()
		FROM Contact a
		INNER JOIN @SyncGoogleContacts b ON a.IdContact = b.MatchedIdContact
		WHERE b.Action = 'AddUpdate'
			AND @GoogleSyncContactsLastSyncTimeStamp > a.DateModified

		INSERT INTO dbo.Contact (
			IdAgent
			,IdAccount
			,IdAccountGroup
			,FirstName
			,LastName
			,DateCreated
			,DateModified
			,Active
			,ExtraInfo
			)
		OUTPUT INSERTED.IdContact
			,INSERTED.ExtraInfo
		INTO @SyncGoogleContactsInserted
		SELECT @IdAgent
			,@IdAccount
			,@IdAccountGroup
			,left(Name, len(Name) - CHARINDEX(' ', REVERSE(Name)))
			,substring(Name, len(Name) - CHARINDEX(' ', REVERSE(Name)) + 2, len(Name))
			,ISNULL(@GoogleSyncContactsLastSyncTimeStamp, GetDate())
			,ISNULL(@GoogleSyncContactsLastSyncTimeStamp, GetDate())
			,1
			,ExternalSyncId
		FROM @SyncGoogleContacts
		WHERE Action = 'AddUpdate'
			AND ISNULL(MatchedIdContact, 0) = 0

		INSERT INTO ContactPhones (
			Idcontact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT a.IdContact
			,0
			,b.Phone
			,0
			,1
		FROM @SyncGoogleContactsInserted a
		INNER JOIN @SyncGoogleContacts b ON a.ExternalSyncId = b.ExternalSyncId

		INSERT INTO ContactEmails (
			Idcontact
			,Email
			,Verified
			,[primary]
			)
		SELECT a.IdContact
			,b.Email
			,0
			,1
		FROM @SyncGoogleContactsInserted a
		INNER JOIN @SyncGoogleContacts b ON a.ExternalSyncId = b.ExternalSyncId

		INSERT INTO ContactTypes (
			IdContact
			,IdContactType
			)
		SELECT IdContact
			,@IdContactType
		FROM @SyncGoogleContactsInserted

		INSERT INTO dbo.Lead (
			IdWebsite
			,IdContact
			,IdUser
			,IdLeadType
			)
		SELECT @IdWebsite
			,IdContact
			,0
			,0
		FROM @SyncGoogleContactsInserted

		UPDATE a
		SET a.ExtraInfo = ''
		FROM Contact a
		INNER JOIN @SyncGoogleContactsInserted b ON a.IdContact = b.IdContact

		INSERT INTO ContactChangeLogs (
			IdContact
			,Action
			,IsProcessed
			,Source
			,DateCreated
			)
		SELECT IdContact
			,'insert'
			,0
			,'Google Sync Insert'
			,Getdate()
		FROM @SyncGoogleContactsInserted

		INSERT INTO Contact_ExternalSync (
			Idcontact
			,ExternalSyncId
			,SyncProviderType
			)
		SELECT IdContact
			,ISNULL(ExternalSyncId, '')
			,2
		FROM @SyncGoogleContactsInserted

		COMMIT TRANSACTION ProcessGoogleContacts
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION ProcessGoogleContacts

		SELECT @Message = Error_message();

		RAISERROR (
				@Message
				,16
				,1
				);

		SELECT - 1 AS Result;
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessGoogleContacts
	TO [crm]