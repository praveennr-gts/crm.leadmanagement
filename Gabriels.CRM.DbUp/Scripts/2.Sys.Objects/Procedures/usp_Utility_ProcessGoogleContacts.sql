SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessGoogleContacts') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessGoogleContacts
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessGoogleContacts]
	@SyncContacts SyncGoogleContactDataTVP READONLY
	,@IdAppUser INT
AS
BEGIN
	DECLARE @Message VARCHAR(MAX)
		,@MinId INT
		,@MaxId INT
		,@TempAction VARCHAR(20)
		,@TempExternalSyncId VARCHAR(200)
		,@TempDateModified DATETIME
		,@TempEmail VARCHAR(200)
		,@TempPhone VARCHAR(100)
		,@TempName VARCHAR(100)
		,@TempIdContact INT
		,@IdAgent VARCHAR(50)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdContact INT = 0
		,@DateModified DATETIME
		

	SET NOCOUNT ON;

	BEGIN TRANSACTION ProcessGoogleContacts;

	BEGIN TRY
		SELECT @IdAgent = IdAgent
			,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
			,@IdAccountGroup = IdAccountGroup
		FROM dbo.vw_AppUser_AppUserContexts
		WHERE IdAppUser = @IdAppUser
			AND DefaultContext = 1

		

		CREATE TABLE #SyncGoogleContacts (
			IdNo INT IDENTITY(1, 1)
			,[Action] VARCHAR(20)
			,ExternalSyncId VARCHAR(200)
			,DateModified DATETIME
			,Email VARCHAR(200)
			,Phone VARCHAR(100)
			,NAME VARCHAR(100)
			,IdContact INT
			)

		INSERT INTO #SyncGoogleContacts (
			[Action]
			,ExternalSyncId
			,DateModified
			,Email
			,Phone
			,NAME
			,IdContact
			)
		SELECT [Action]
			,ExternalSyncId
			,DateModified
			,Email
			,Phone
			,NAME
			,IdContact
		FROM @SyncContacts

		SELECT @MinId = Min(IdNo)
			,@MaxId = Max(IdNo)
		FROM #SyncGoogleContacts

		WHILE @MinId <= @MaxId
		BEGIN
			SELECT @TempAction = [Action]
				,@TempExternalSyncId = ExternalSyncId
				,@TempDateModified = DateModified
				,@TempEmail = Email
				,@TempPhone = Phone
				,@TempName = NAME
				,@TempIdContact = IdContact
			FROM #SyncGoogleContacts
			WHERE IdNo = @MinId

			IF @TempAction = 'Delete'
			BEGIN
				SET @TempDateModified = (
						SELECT GoogleSyncContactsLastSyncTimeStamp
						FROM AppUser_GoogleSync
						WHERE IdAppUser = @IdAppUser
						)
				SET @IdContact = (
						SELECT TOP 1 a.IdContact
						FROM dbo.Contact a
						INNER JOIN Contact_ExternalSync b ON a.IdContact = b.IdContact
						INNER JOIN #SyncGoogleContacts c ON b.ExternalSyncId = c.ExternalSyncId
							OR b.IdContact = c.IdContact
						WHERE c.IdNo = @MinId
							AND a.Active <> 0
							AND b.SyncProviderType = 2
						)

				INSERT INTO ContactChangeLogs (
					IdContact
					,Action
					,IsProcessed
					,Source
					,DateCreated
					)
				SELECT @IdContact
					,'delete'
					,0
					,'Google Sync Delete'
					,Getdate()
			END
			ELSE IF @TempAction = 'AddUpdate'
			BEGIN
				SELECT @IdContact = a.IdContact
					,@DateModified = a.DateModified
				FROM dbo.Contact a
				INNER JOIN Contact_ExternalSync b ON a.IdContact = b.IdContact
				INNER JOIN #SyncGoogleContacts c ON b.ExternalSyncId = c.ExternalSyncId
					OR b.IdContact = c.IdContact
				WHERE c.IdNo = @MinId
					AND b.SyncProviderType = 2

				IF @IdContact > 0
					AND @TempDateModified >= @DateModified
				BEGIN
					UPDATE Contact
					SET FirstName = left(@TempName, len(@TempName)-CHARINDEX(' ', REVERSE(@TempName))) 
					,LastName = substring(@TempName, len(@TempName)-CHARINDEX(' ', REVERSE(@TempName))+2, len(@TempName))
					,DateModified = ISNULL(@TempDateModified, GetDate())
					WHERE IdContact = @IdContact

					UPDATE ContactEmails
					SET Email = @TempEmail
					WHERE IdContact = @IdContact
						AND [Primary] = 1

					UPDATE contactphones
					SET Phone = @TempPhone
					WHERE IdContact = @IdContact
						AND [Primary] = 1

					UPDATE Contact_ExternalSync
					SET ExternalSyncId = ISNULL(@TempExternalSyncId, ExternalSyncId)
					WHERE IdContact = @IdContact
					AND SyncProviderType=2

					INSERT INTO ContactChangeLogs (
						IdContact
						,Action
						,IsProcessed
						,Source
						,DateCreated
						)
					SELECT @IdContact
						,'Update'
						,0
						,'Google Sync Update'
						,Getdate()
				END
				ELSE IF @IdContact = 0
				BEGIN
					INSERT INTO dbo.Contact (
						IdAgent
						,IdAccount
						,IdAccountGroup
						,FirstName
						,LastName
						,DateCreated
						,DateModified
						,Active
						)
					VALUES (
						@IdAgent
						,@IdAccount
						,@IdAccountGroup
						,left(@TempName, len(@TempName)-CHARINDEX(' ', REVERSE(@TempName))) 
						,substring(@TempName, len(@TempName)-CHARINDEX(' ', REVERSE(@TempName))+2, len(@TempName))
						,@TempDateModified
						,@TempDateModified
						,1
						)

					SET @IdContact = SCOPE_IDENTITY()

					INSERT INTO ContactPhones (
						Idcontact
						,IdPhoneType
						,Phone
						,Verified
						,[Primary]
						)
					SELECT @IdContact
						,0
						,@TempPhone
						,0
						,1

					INSERT INTO ContactEmails (
						Idcontact
						,Email
						,Verified
						,[primary]
						)
					SELECT @IdContact
						,@TempEmail
						,0
						,1

					INSERT INTO ContactChangeLogs (
						IdContact
						,Action
						,IsProcessed
						,Source
						,DateCreated
						)
					SELECT @IdContact
						,'insert'
						,0
						,'Google Sync Insert'
						,Getdate()

					INSERT INTO Contact_ExternalSync (
						Idcontact
						,ExternalSyncId
						,SyncProviderType
						)
					SELECT @IdContact
						,ISNULL(@TempExternalSyncId, '')
						,2
				END
			END

			SET @MinId = @MinId + 1
			SET @IdContact = 0
		END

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
