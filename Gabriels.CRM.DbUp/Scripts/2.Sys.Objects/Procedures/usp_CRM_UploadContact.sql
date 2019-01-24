SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UploadContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_UploadContact] @IdContactGroup INT
	,@IdAgent VARCHAR(50)
	,@IdAccount INT
	,@IdAccountGroup INT
	,@Name NVARCHAR(100)
	,@Email NVARCHAR(150)
	,@ExtraInfo VARCHAR(MAX) = '[]'
	,@Tag VARCHAR(MAX) = ''
	,@IdParentContact INT = NULL
	,@Consultant VARCHAR(200) = NULL
	,@Title VARCHAR(32) = NULL
	,@AutoConvertToLead BIT = 0
	,@Phone VARCHAR(150) = NULL
	,@IdContactType VARCHAR(30) = NULL
	,@Company VARCHAR(128) = NULL
	,@Address1 VARCHAR(150) = NULL
	,@Address2 VARCHAR(150) = NULL
	,@City VARCHAR(50) = NULL
	,@State VARCHAR(50) = NULL
	,@Zip VARCHAR(20) = NULL
	,@Country VARCHAR(30) = NULL
	,@Notes VARCHAR(max) = NULL
	,@SubscribedToEmails BIT = NULL
	,@CommercialBudget DECIMAL(14, 2) = NULL
	,@ResidentialBudget DECIMAL(14, 2) = NULL
	,@RenterBudget DECIMAL(14, 2) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO taggggs (
		IdContactGroup
		,IdAgent
		,IdAccount
		,IdAccountGroup
		,NAME
		,Email
		,ExtraInfo
		,Tag
		,IdParentContact
		,Consultant
		,Title
		,AutoConvertToLead
		,Phone
		,IdContactType
		,Company
		,Address1
		,Address2
		,City
		,STATE
		,Zip
		,Country
		,Notes
		,SubscribedToEmails
		,CommercialBudget
		,ResidentialBudget
		,RenterBudget
		)
	SELECT @IdContactGroup
		,@IdAgent
		,@IdAccount
		,@IdAccountGroup
		,@Name
		,@Email
		,@ExtraInfo
		,@Tag
		,@IdParentContact
		,@Consultant
		,@Title
		,@AutoConvertToLead
		,@Phone
		,@IdContactType
		,@Company
		,@Address1
		,@Address2
		,@City
		,@State
		,@Zip
		,@Country
		,@Notes
		,@SubscribedToEmails
		,@CommercialBudget
		,@ResidentialBudget
		,@RenterBudget

	BEGIN TRY
		BEGIN TRANSACTION

		DECLARE @IdContact INT
			,@MinId INT = 0
			,@MaxId INT = 0
			,@TagValue VARCHAR(MAX)
			,@IdCompany INT
			,@IdWebsite INT
			,@IdLead INT
			,@IdAppUser INT
			,@IdTag INT
			,@ErrorMessage VARCHAR(4000)
			,@CountOfTag INT
			,@MinTag INT
			,@MaxTag INT

		SELECT @IdAppUser = IdAppUser
			,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		FROM AppUser WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
				OR @IdAccount = 0
				)
			AND IdRecord = @IdAgent

		SELECT @IdWebsite = IdWebsite
		FROM Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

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

		SELECT @IdContact = a.IdContact
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN ContactEmails b WITH (NOLOCK) ON a.idcontact = b.IdContact
			AND b.[Primary] = 1
		WHERE ISNULL(b.Email, '') = ISNULL(@EmailCheck, '')
			AND ISNULL(NAME, '') = ISNULL(@Name, '')
			AND IdAccount = @IdAccount
			AND IdAccountGroup = @IdAccountGroup
			AND ISNULL(IdAgent, '') = ISNULL(@IdAgent, '')
			AND Active = 1

		IF @IdContact IS NULL
		BEGIN
			INSERT INTO dbo.Contact (
				IdContactGroup
				,IdParentContact
				,IdAgent
				,IdAccount
				,IdAccountGroup
				,NAME
				,ExtraInfo
				,DateCreated
				,Active
				,DateModified
				,Consultant
				,SubscribedToEmails
				,Title
				,IdCompany
				,AdditionalInfo
				)
			VALUES (
				@IdContactGroup
				,@IdParentContact
				,ISNULL(@IdAgent, '')
				,@IdAccount
				,@IdAccountGroup
				,ISNULL(@Name, '')
				,@ExtraInfo
				,-- ExtraInfo - varchar(max)
				GETDATE()
				,-- DateCreated - datetime
				1
				,-- Active - char(1)
				Getdate()
				,ISNULL(@Consultant, '')
				,ISNULL(@SubscribedToEmails, 1)
				,@Title
				,@IdCompany
				,@Notes
				)

			SET @IdContact = SCOPE_IDENTITY()

			INSERT INTO Contact_ExternalSync (
				Idcontact
				,ExternalSyncId
				,SyncProviderType
				)
			SELECT @IdContact
				,''
				,1

			IF ISNULL(@Notes, '') <> ''
				INSERT INTO Contact_Note (
					IdContact
					,Note
					,IdUser
					)
				SELECT @Idcontact
					,@Notes
					,@IdAppUser

			CREATE TABLE #Tag (
				IdNo INT
				,TagName VARCHAR(MAX)
				)

			INSERT INTO #Tag (
				IdNo
				,TagName
				)
			SELECT IdNo = a.Id
				,TagName = a.Value
			FROM dbo.Split(@Tag, '^') a
			WHERE ISNULL(a.Value, '') <> ''

			SELECT @MinId = MIN(IdNo)
				,@MaxId = MAX(IdNo)
			FROM #Tag

			WHILE @MinId <= @MaxID
			BEGIN
				SELECT @TagValue = TagName
				FROM #Tag
				WHERE IdNo = @MinId

				SELECT @IdTag = IdTag
				FROM Configuration_Tags WITH (NOLOCK)
				WHERE IdAccountGroup = @IdAccountGroup
					AND (
						IdAccount = @IdAccount
						OR IdAccount = 0
						OR @IdAccount = 0
						)
					AND NAME = @TagValue
					AND (
						IdAppUser = @IdAppUser
						OR IsCompany = 1
						OR IsPredefined = 1
						)
				ORDER BY CASE 
						WHEN IdAppUser = @IdAppUser
							THEN 2
						ELSE 1
						END

				IF ISNULL(@IdTag, '') <> ''
					INSERT INTO ContactTag (
						IdContact
						,IdTag
						,Active
						)
					VALUES (
						@IdContact
						,@IdTag
						,1
						)
				ELSE
				BEGIN
					INSERT INTO Configuration_Tags (
						NAME
						,IsPredefined
						,IdAccountGroup
						,IdAccount
						,IdAppUser
						,IsCompany
						)
					SELECT @TagValue
						,0
						,@IdAccountGroup
						,@IdAccount
						,@IdAppUser
						,CASE 
							WHEN @IdAppUser > 0
								THEN 0
							ELSE 1
							END

					SET @IdTag = SCOPE_IDENTITY()

					UPDATE Configuration_Tags
					SET [Key] = LOWER(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdTag))
					WHERE IdTag = @IdTag

					INSERT INTO ContactTag (
						IdContact
						,IdTag
						,Active
						)
					VALUES (
						@IdContact
						,@IdTag
						,1
						)
				END

				SET @MinId = @MinId + 1
				SET @IdTag = NULL
				SET @TagValue = NULL
			END

			CREATE TABLE #Phone (
				IdPhone INT Identity(1, 1)
				,Phone VARCHAR(100)
				)

			INSERT INTO #Phone (Phone)
			SELECT Phone = a.Value
			FROM dbo.Split(@Phone, '^') a
			WHERE ISNULL(a.Value, '') <> ''

			INSERT INTO ContactPhones (
				IdContact
				,IdPhoneType
				,Phone
				,Verified
				,[Primary]
				)
			SELECT @IdContact
				,0
				,Phone
				,0
				,CASE 
					WHEN IdPhone = 1
						THEN 1
					ELSE 0
					END
			FROM #Phone

			INSERT INTO ContactEmails (
				IdContact
				,Email
				,Verified
				,[Primary]
				)
			SELECT @IdContact
				,Email
				,0
				,CASE 
					WHEN IdEmail = 1
						THEN 1
					ELSE 0
					END
			FROM #Email

			IF ISNULL(@Company, '') <> ''
			BEGIN
				INSERT INTO ContactCompanies (
					IdWebsite
					,NAME
					)
				SELECT @IdWebsite
					,@Company

				SET @IdCompany = SCOPE_IDENTITY()

				UPDATE Contact
				SET IdCompany = @IdCompany
				WHERE Idcontact = @Idcontact
			END

			IF ISNULL(@Address1, '') <> ''
				OR ISNULL(@Address2, '') <> ''
				OR ISNULL(@City, '') <> ''
				OR ISNULL(@State, '') <> ''
				OR ISNULL(@Zip, '') <> ''
				OR ISNULL(@Country, '') <> ''
				INSERT INTO ContactAddresses (
					Idcontact
					,Address1
					,Address2
					,City
					,STATE
					,Zip
					,Country
					)
				SELECT @Idcontact
					,@Address1
					,@Address2
					,@City
					,@State
					,@Zip
					,@Country

			CREATE TABLE #ContactType (
				IdContactType INT Identity(1, 1)
				,ContactType INT
				)

			INSERT INTO #ContactType (ContactType)
			SELECT Convert(INT, a.Value)
			FROM dbo.Split(@IdContactType, '^') a
			WHERE ISNULL(a.Value, '') <> ''

			INSERT INTO ContactTypes (
				IdContact
				,IdContactType
				)
			SELECT @IdContact
				,ContactType
			FROM #ContactType

			IF @AutoConvertToLead = 1
			BEGIN
				INSERT INTO dbo.Lead (
					IdWebsite
					,IdContact
					,IdUser
					,IdLeadStatus
					,IdLeadType
					)
				VALUES (
					0
					,-- IdWebsite - int
					@IdContact
					,-- IdContact - int
					0
					,-- IdUser - int
					10
					,-- IdLeadStatus - int
					40 -- LeadFlag - varchar(max)
					)

				SET @IdLead = SCOPE_IDENTITY()

				IF NOT EXISTS (
						SELECT 1
						FROM ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
					INSERT INTO ContactTypes (
						IdContact
						,IdContactType
						)
					SELECT @IdContact
						,IdContactType
					FROM Contact_ContactTypes WITH (NOLOCK)
					WHERE NAME = 'Residential Buyer'

				IF EXISTS (
						SELECT 1
						FROM Contact_ContactTypes WITH (NOLOCK)
						WHERE NAME IN (
								'Residential Buyer'
								,'Commercial Buyer'
								)
							AND IdContactType IN (
								SELECT ContactType
								FROM #ContactType
								)
							AND (
								ISNULL(@ResidentialBudget, 0) > 0
								OR ISNULL(@CommercialBudget, 0) > 0
								)
						)
					INSERT INTO ContactPreference (
						IdContact
						,ResidentialBudget
						,CommercialBudget
						)
					SELECT @IdContact
						,@ResidentialBudget
						,@CommercialBudget

				IF EXISTS (
						SELECT 1
						FROM Contact_ContactTypes WITH (NOLOCK)
						WHERE NAME IN ('Renter')
							AND IdContactType IN (
								SELECT ContactType
								FROM #ContactType
								)
							AND ISNULL(@RenterBudget, 0) > 0
						)
					INSERT INTO RenterPreference (
						IdContact
						,Budget
						,Address1
						,Country
						,City
						,Zip
						,Bedrooms
						,Bathrooms
						)
					SELECT @IdContact
						,@RenterBudget
						,'' ---Address1
						,'' ---Country
						,'' ---City
						,'' ---Zip
						,0 ---Bedrooms
						,0 ---Bathrooms
			END

			-------------------------------------------------------------------------------------------------------------------------
			-- Sync in ContactChangeLogs
			-------------------------------------------------------------------------------------------------------------------------
			INSERT INTO ContactChangeLogs (
				IdContact
				,[Action]
				,[Source]
				)
			SELECT @IdContact
				,'insert'
				,'aws::upload::usp_CRM_UploadContact'
		END
		ELSE
			SET @ErrorMessage = 'Duplicated Contact : ' + @Name + ' / ' + @Email

		SELECT @IdContact AS IdContact
			,ISNULL(@IdLead, - 1) AS IdLead
			,@ErrorMessage AS ErrorMessage

		COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION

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
	ON [dbo].usp_CRM_UploadContact
	TO [crm]