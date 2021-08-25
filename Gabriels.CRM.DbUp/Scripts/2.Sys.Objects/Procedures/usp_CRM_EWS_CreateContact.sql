SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_EWS_CreateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_EWS_CreateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_EWS_CreateContact] @IdAppUser INT
	,@Name NVARCHAR(100)
	,@Email NVARCHAR(150)
	,@Phone VARCHAR(100) = NULL
	,@DateModified DATETIME = NULL
	,@ExternalSyncId VARCHAR(200) = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		BEGIN TRAN

		DECLARE @IdContact INT
			,@IdContactType INT
			,@IdWebsite INT
			,@IdLead INT
			,@FirstName VARCHAR(200)
			,@LastName VARCHAR(200)
			,@AccountHierarchy NVARCHAR(255)
			,@IdAgent VARCHAR(50)
			,@IdAccount INT
			,@IdAccountGroup INT

		SELECT @IdAgent = CASE 
				WHEN RecordType = 2
					THEN IdAgent
				ELSE NULL
				END
			,@IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM dbo.AppUser_Contexts A
		WHERE IdAppUser = @IdAppUser
			AND IsDefault = 1

		SELECT @IdWebsite = IdWebsite
			,@AccountHierarchy = AccountHierarchy
		FROM Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

		CREATE TABLE #Email (
			IdEmail INT Identity(1, 1)
			,Email VARCHAR(100)
			)

		INSERT INTO #Email (Email)
		SELECT Email = a.Value
		FROM dbo.Split(@Email, '^') a
		WHERE ISNULL(a.Value, '') <> ''

		DECLARE @EmailCheck VARCHAR(150)

		SELECT @EmailCheck = Email
		FROM #Email
		WHERE IdEmail = 1

		IF ISNULL(@Name, '') <> ''
		BEGIN
			SET @FirstName = LTRIM(RTRIM(left(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)))))
			SET @LastName = LTRIM(RTRIM(substring(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)) + 2, len(@Name))))
		END

		SELECT @IdContact = a.IdContact
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN ContactEmails b WITH (NOLOCK) ON a.IdContact = b.IdContact
			AND b.[Primary] = 1
		WHERE ISNULL(b.Email, '') = ISNULL(@EmailCheck, '')
			AND ISNULL(a.FirstName, '') = ISNULL(@FirstName, '')
			AND ISNULL(a.LastName, '') = ISNULL(@LastName, '')
			AND IdAccount = @IdAccount
			AND IdAccountGroup = @IdAccountGroup
			AND ISNULL(IdAgent, '') = ISNULL(@IdAgent, '')
			AND Active = 1

		IF @IdContact IS NULL
		BEGIN
			INSERT INTO dbo.Contact (
				IdAgent
				,IdAccount
				,IdAccountGroup
				,FirstName
				,LastName
				,DateCreated
				,Active
				,DateModified
				,SubscribedToEmails
				,IdContactStatus
				,AccountHierarchy
				)
			VALUES (
				ISNULL(@IdAgent, '')
				,@IdAccount
				,@IdAccountGroup
				,ISNULL(@FirstName, '')
				,ISNULL(@LastName, '')
				,GETDATE()
				,-- DateCreated - datetime
				1
				,-- Active - char(1)
				@DateModified
				,1
				,10
				,@AccountHierarchy
				)

			SET @IdContact = SCOPE_IDENTITY()

			IF ISNULL(@Email, '') <> ''
			BEGIN
				INSERT INTO ContactEmails (
					IdContact
					,Email
					,Verified
					,[Primary]
					)
				SELECT @IdContact
					,@Email
					,0
					,1
			END

			IF ISNULL(@Phone, '') <> ''
			BEGIN
				INSERT INTO ContactPhones (
					IdContact
					,IdPhoneType
					,Phone
					,Verified
					,[Primary]
					)
				SELECT @IdContact
					,0
					,@Phone
					,0
					,1
			END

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

			INSERT INTO dbo.Lead (
				IdWebsite
				,IdContact
				,IdUser
				,IdLeadType
				,LeadFlag
				)
			VALUES (
				@IdWebsite
				,-- IdWebsite - int
				@IdContact
				,0
				,-- IdUser - int				
				10
				,-- Web Lead
				''
				)

			SET @IdLead = SCOPE_IDENTITY()

			EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
				,@IdLeadContact = @IdContact
				,@ActivityType = 1
				,@IdAgent = @IdAgent
				,@IdRecord = ''
				,@Comments = 'Lead Assigned'

			IF NOT EXISTS (
					SELECT 1
					FROM dbo.ContactTypes WITH (NOLOCK)
					WHERE IdContact = @IdContact
						AND IdContactType = @IdContactType
					)
				INSERT INTO ContactTypes (
					Idcontact
					,IdContactType
					)
				SELECT @IdContact
					,@IdContactType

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
				,'EWS Contact'
				,getdate()
		END

		IF NOT EXISTS (
				SELECT 1
				FROM Contact_ExternalSync WITH (NOLOCK)
				WHERE IdContact = @IdContact
					AND SyncProviderType = @SyncProviderType
				)
			INSERT INTO Contact_ExternalSync (
				Idcontact
				,ExternalSyncId
				,SyncProviderType
				)
			SELECT @IdContact
				,ISNULL(@ExternalSyncId, '')
				,@SyncProviderType

		SELECT ISNULL(@IdContact, - 1) AS IdContact

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EWS_CreateContact
	TO [crm]