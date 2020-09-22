SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_EWS_UpdateContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_EWS_UpdateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_EWS_UpdateContact] @IdContact INT
	,@Name VARCHAR(200)
	,@Email VARCHAR(200)
	,@Phone VARCHAR(100)
	,@DateModified DATETIME
	,@IdAppUserContext VARCHAR(500)
	,@SyncProviderType INT = 1
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@FirstName VARCHAR(200)
		,@LastName VARCHAR(200)
		,@AccountHierarchy NVARCHAR(200)

	IF ISNULL(@Name, '') <> ''
	BEGIN
		SET @FirstName = LTRIM(RTRIM(left(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)))))
		SET @LastName = LTRIM(RTRIM(substring(@Name, len(@Name) - CHARINDEX(' ', REVERSE(@Name)) + 2, len(@Name))))
	END

	SELECT @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.[vw_AppUser_AppUserContexts] WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT 1
			FROM Contact WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND IdContact = @IdContact
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		UPDATE Contact
		SET FirstName = ISNULL(@FirstName, FirstName)
			,LastName = ISNULL(@LastName, LastName)
			,DateModified = @DateModified
		WHERE IdContact = @IdContact

		IF EXISTS (
				SELECT 1
				FROM ContactEmails WITH (NOLOCK)
				WHERE IdContact = @IdContact
					AND [Primary] = 1
				)
			UPDATE ContactEmails
			SET Email = @Email
			WHERE IdContact = @IdContact
				AND [Primary] = 1
		ELSE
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

		IF EXISTS (
				SELECT 1
				FROM ContactPhones WITH (NOLOCK)
				WHERE IdContact = @IdContact
					AND [Primary] = 1
				)
			UPDATE ContactPhones
			SET Phone = @Phone
			WHERE IdContact = @IdContact
				AND [Primary] = 1
		ELSE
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
			,'EWS Update'
			,Getdate()
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EWS_UpdateContact
	TO [crm]