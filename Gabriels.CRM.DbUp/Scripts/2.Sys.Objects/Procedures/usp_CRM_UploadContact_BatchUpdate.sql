SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UploadContact_BatchUpdate') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact_BatchUpdate
GO

CREATE PROCEDURE usp_CRM_UploadContact_BatchUpdate @IdContact INT
	,@Name NVARCHAR(100)
	,@Tag VARCHAR(MAX) = ''
	,@ContactEmails ContactEmailTVP READONLY
	,@ContactPhones ContactPhoneTVP READONLY
	,@Consultant VARCHAR(200) = NULL
	,@Budget DECIMAL(14, 2) = NULL
	,@IdAgent VARCHAR(50)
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
			,@MinId INT
			,@MaxId INT
			,@TagId INT
			,@TagValue VARCHAR(100)

		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM dbo.Contact WITH (NOLOCK)
		WHERE IdContact = @IdContact

		SELECT @IdAppUser = IdAppuser
		FROM AppUser WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
			AND IdRecord = @IdAgent

		UPDATE Contact
		SET NAME = @Name
			,Budget = @Budget
			,Consultant = @Consultant
		WHERE IdContact = @IdContact

		UPDATE ContactTag
		SET Active = 0
		WHERE Idcontact = @IdContact

		CREATE TABLE #Tag (
			IdNo INT Identity(1, 1)
			,TagName VARCHAR(100)
			)

		INSERT INTO #Tag (TagName)
		SELECT TagName = a.Value
		FROM dbo.Split(@Tag, ',') a
		WHERE ISNULL(a.value, '') <> ''

		SELECT @MinId = MIN(IdNo)
			,@MaxId = MAX(IdNo)
		FROM #Tag

		WHILE @MinId <= @MaxID
		BEGIN
			SELECT @TagValue = TagName
			FROM #Tag
			WHERE IdNo = @MinId

			SELECT @TagId = IdTag
			FROM Configuration_Tags
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					OR @IdAccount = 0
					)
				AND NAME = @TagValue
				AND isnull(IdAppUser, '') = isnull(@IdAppUser, '')

			IF ISNULL(@TagId, '') <> ''
				INSERT INTO ContactTag (
					IdContact
					,IdTag
					,Active
					)
				VALUES (
					@IdContact
					,@TagId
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
					)
				SELECT @TagValue
					,0
					,@IdAccountGroup
					,@IdAccount
					,@IdAppUser

				SET @TagId = SCOPE_IDENTITY()

				INSERT INTO ContactTag (
					IdContact
					,IdTag
					,Active
					)
				VALUES (
					@IdContact
					,@TagId
					,1
					)
			END

			SET @MinId = @MinId + 1
			SET @TagId=NULL
		END

		UPDATE ContactEmails
		SET [Primary] = 0
		WHERE Idcontact = @Idcontact
			AND IdContactEmail NOT IN (
				SELECT IdContactEmail
				FROM @ContactEmails
				WHERE [Primary] = 1
				)

		DELETE
		FROM ContactEmails
		WHERE IdContactEmail IN (
				SELECT IdContactEmail
				FROM @ContactEmails
				WHERE Action = 'delete'
				)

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
		WHERE Action = 'add'
		AND Email NOT IN(Select Email From ContactEmails Where IdContact=@IdContact)

		UPDATE a
		SET a.Email = b.Email
			,a.Verified = b.Verified
			,a.[Primary] = b.[Primary]
		FROM ContactEmails a
		INNER JOIN @ContactEmails b ON a.IdContactEmail = b.IdContactEmail
		WHERE b.Action = 'update'

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM ContactEmails
				WHERE IDCONTACT = @IdContact
					AND [Primary] = 1
				)
			AND NOT EXISTS (
				SELECT TOP 1 1
				FROM @ContactEmails
				WHERE ISNULL(IdContactEmail, 0) > 1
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

		UPDATE ContactPhones
		SET [Primary] = 0
		WHERE Idcontact = @Idcontact
			AND IdContactPhone NOT IN (
				SELECT IdContactPhone
				FROM @ContactPhones
				WHERE [Primary] = 1
				)

		DELETE
		FROM ContactPhones
		WHERE IdContactPhone IN (
				SELECT IdContactPhone
				FROM @ContactPhones
				WHERE Action = 'delete'
				)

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
		WHERE Action = 'add'
		AND Phone NOT IN(Select Phone From ContactPhones Where IdContact=@IdContact)

		UPDATE a
		SET a.IdPhoneType = b.IdPhoneType
			,a.Phone = b.Phone
			,a.Verified = b.Verified
			,a.[Primary] = b.[Primary]
		FROM ContactPhones a
		INNER JOIN @ContactPhones b ON a.IdContactPhone = b.IdContactPhone
		WHERE b.Action = 'update'

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM ContactPhones
				WHERE IDCONTACT = @IdContact
					AND [Primary] = 1
				)
			AND NOT EXISTS (
				SELECT TOP 1 1
				FROM @ContactPhones
				WHERE ISNULL(IdContactPhone, 0) > 1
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
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UploadContact_BatchUpdate
	TO [crm]
