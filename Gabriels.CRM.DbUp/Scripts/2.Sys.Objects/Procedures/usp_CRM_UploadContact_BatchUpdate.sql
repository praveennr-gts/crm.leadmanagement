SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UploadContact_BatchUpdate') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact_BatchUpdate
GO

CREATE PROCEDURE [dbo].[usp_CRM_UploadContact_BatchUpdate] @IdContact INT
	,@Name NVARCHAR(100)
	,@Tag VARCHAR(MAX) = ''
	,@ContactEmails ContactEmailTVP READONLY
	,@ContactPhones ContactPhoneTVP READONLY
	,@Consultant VARCHAR(200) = NULL
	,@CommercialBudget DECIMAL(14, 2) = NULL
	,@ResidentialBudget DECIMAL(14, 2) = NULL
	,@RenterBudget DECIMAL(14, 2) = NULL
	,@IdAgent VARCHAR(50)
	,@SubscribedToEmails BIT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Contact WITH (NOLOCK)
			WHERE IdContact = @IdContact
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		DECLARE @IdAccountGroup INT
			,@IdAccount INT
			,@IdAppUser INT

		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM dbo.Contact WITH (NOLOCK)
		WHERE IdContact = @IdContact

		SELECT @IdAppUser = IdAppuser
		FROM AppUser WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
			AND IdRecord = @IdAgent

		INSERT INTO [Archive_Contact_Upload] (
			IdContact
			,IdParentContact
			,IdContactGroup
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,NAME
			,ExtraInfo
			,DateCreated
			,Active
			,SubscribedToEmails
			,DateModified
			,Consultant
			,Title
			,IdCompany
			,AdditionalInfo
			)
		SELECT IdContact
			,IdParentContact
			,IdContactGroup
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,NAME
			,ExtraInfo
			,DateCreated
			,Active
			,SubscribedToEmails
			,DateModified
			,Consultant
			,Title
			,IdCompany
			,AdditionalInfo
		FROM Contact
		WHERE IdContact = @IdContact

		UPDATE Contact
		SET NAME = @Name
			,Consultant = @Consultant
			,SubscribedToEmails = ISNULL(@SubscribedToEmails, SubscribedToEmails)
		WHERE IdContact = @IdContact

		INSERT INTO [Archive_ContactTag_Upload] (
			IdNo
			,IdContact
			,Tag
			,Active
			,IdTag
			)
		SELECT IdNo
			,IdContact
			,Tag
			,Active
			,IdTag
		FROM ContactTag
		WHERE IdContact = @IdContact

		UPDATE ContactTag
		SET Active = 0
		WHERE Idcontact = @IdContact

		CREATE TABLE #Tag (
			IdTag INT
			,TagName VARCHAR(100)
			)

		INSERT INTO #Tag (TagName)
		SELECT TagName = a.Value
		FROM dbo.Split(@Tag, '^') a
		WHERE ISNULL(a.value, '') <> ''

		UPDATE T
		SET T.IdTag = M.IdTag
		FROM #Tag T
		INNER JOIN (
			SELECT TOP 1 C.IdTag
				,C.NAME
			FROM Configuration_Tags C
			INNER JOIN #Tag T ON C.IdAccountGroup = @IdAccountGroup
				AND (
					C.IdAccount = @IdAccount
					OR C.IdAccount = 0
					OR @IdAccount = 0
					)
				AND T.TagName = C.NAME
				AND (
					ISNULL(IdAppUser, '') = ISNULL(@IdAppUser, '')
					OR IsCompany = 1
					OR IsPredefined = 1
					)
			ORDER BY CASE 
					WHEN @IdAppUser = IdAppUser
						THEN 1
					ELSE 2
					END
			) M ON TagName = M.NAME

		UPDATE T
		SET T.IdTag = M.IdTag
		FROM #Tag T
		INNER JOIN (
			SELECT TOP 1 C.IdTag
				,C.NAME
			FROM Configuration_Tags C
			INNER JOIN #Tag T ON C.IdAccountGroup = @IdAccountGroup
				AND (
					C.IdAccount = @IdAccount
					OR C.IdAccount = 0
					OR @IdAccount = 0
					)
				AND T.TagName = C.NAME
				AND (
					ISNULL(IdAppUser, '') = ISNULL(@IdAppUser, '')
					OR IsCompany = 1
					OR IsPredefined = 1
					)
			ORDER BY CASE 
					WHEN @IdAppUser = IdAppUser
						THEN 1
					ELSE 2
					END
			) M ON TagName = M.NAME

		INSERT INTO ContactTag (
			IdContact
			,IdTag
			,Active
			)
		SELECT @IdContact
			,IdTag
			,1
		FROM #Tag

		INSERT INTO Archive_ContactEmails_Upload (
			IdContactEmail
			,IdContact
			,Email
			,Verified
			,[Primary]
			)
		SELECT IdContactEmail
			,IdContact
			,Email
			,Verified
			,[Primary]
		FROM ContactEmails
		WHERE IdContact = @IdContact

		DELETE
		FROM ContactEmails
		WHERE Email NOT IN (
				SELECT Email
				FROM @ContactEmails
				)
			AND Idcontact = @Idcontact

		INSERT INTO ContactEmails (
			IdContact
			,Email
			,Verified
			,[Primary]
			)
		SELECT @IdContact
			,Email
			,Verified
			,[Primary]
		FROM @ContactEmails
		WHERE Email NOT IN (
				SELECT Email
				FROM ContactEmails WITH (NOLOCK)
				WHERE IdContact = @IdContact
				)

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM ContactEmails
				WHERE IDCONTACT = @IdContact
					AND [Primary] = 1
				)
			AND EXISTS (
				SELECT TOP 1 1
				FROM @ContactEmails
				)
		BEGIN
			UPDATE ContactEmails
			SET [Primary] = 1
			WHERE Idcontact = @IdContact
				AND Email = (
					SELECT TOP 1 Email
					FROM @ContactEmails
					WHERE [Primary] = 1
					)
		END

		INSERT INTO [Archive_ContactPhones_Upload] (
			IdContactPhone
			,IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT IdContactPhone
			,IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
		FROM ContactPhones
		WHERE IdContact = @IdContact

		DELETE
		FROM ContactPhones
		WHERE Phone NOT IN (
				SELECT Phone
				FROM @ContactPhones
				)
			AND Idcontact = @Idcontact

		INSERT INTO ContactPhones (
			IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT @IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
		FROM @ContactPhones
		WHERE Phone NOT IN (
				SELECT Phone
				FROM ContactPhones WITH (NOLOCK)
				WHERE IdContact = @IdContact
				)

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM ContactPhones
				WHERE IDCONTACT = @IdContact
					AND [Primary] = 1
				)
			AND EXISTS (
				SELECT TOP 1 1
				FROM @ContactPhones
				)
		BEGIN
			UPDATE ContactPhones
			SET [Primary] = 1
			WHERE Idcontact = @IdContact
				AND Phone = (
					SELECT TOP 1 Phone
					FROM @ContactPhones
					WHERE [Primary] = 1
					)
		END

		IF EXISTS (
				SELECT 1
				FROM Contact_ContactTypes WITH (NOLOCK)
				WHERE NAME IN (
						'Residential Buyer'
						,'Commercial Buyer'
						)
					AND IdContactType IN (
						SELECT IdContactType
						FROM ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
				)
		BEGIN
			IF NOT EXISTS (
					SELECT 1
					FROM ContactPreference WITH (NOLOCK)
					WHERE IDContact = @IdContact
					)
				INSERT INTO ContactPreference (
					IdContact
					,ResidentialBudget
					,CommercialBudget
					)
				SELECT @IdContact
					,@ResidentialBudget
					,@CommercialBudget
			ELSE
			BEGIN
				INSERT INTO Archive_ContactPreference_Upload (
					IdContact
					,ResidentialBudget
					,CommercialBudget
					)
				SELECT IdContact
					,ResidentialBudget
					,CommercialBudget
				FROM ContactPreference
				WHERE IdContact = @IdContact

				UPDATE ContactPreference
				SET ResidentialBudget = ISNULL(@ResidentialBudget, ResidentialBudget)
					,CommercialBudget = ISNULL(@CommercialBudget, CommercialBudget)
				WHERE IdContact = @IdContact
			END
		END

		IF EXISTS (
				SELECT 1
				FROM Contact_ContactTypes WITH (NOLOCK)
				WHERE NAME = 'Renter'
					AND IdContactType IN (
						SELECT IdContactType
						FROM ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
				)
		BEGIN
			IF NOT EXISTS (
					SELECT 1
					FROM RenterPreference WITH (NOLOCK)
					WHERE IDContact = @IdContact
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
					,''
					,''
					,''
					,''
					,0
					,0
			ELSE
			BEGIN
				INSERT INTO Archive_RenterPreference_Upload (
					IdContact
					,Budget
					)
				SELECT IdContact
					,Budget
				FROM RenterPreference
				WHERE IdContact = @IdContact

				UPDATE RenterPreference
				SET Budget = ISNULL(@RenterBudget, Budget)
				WHERE IdContact = @IdContact
			END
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
			,'aws::batchupdate::usp_CRM_UploadContact_BatchUpdate'

		SELECT @IdContact AS IdContact
			,STUFF((
					SELECT ',' + Con.[Key]
					FROM ContactTag CT WITH (NOLOCK)
					INNER JOIN Configuration_Tags con ON CT.IdTag = con.IdTag
					WHERE CT.IdContact = @IdContact
						AND ISNULL(CT.Active, 1) = 1
					FOR XML PATH('')
					), 1, 1, '') AS Tags
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UploadContact_BatchUpdate
	TO [crm]