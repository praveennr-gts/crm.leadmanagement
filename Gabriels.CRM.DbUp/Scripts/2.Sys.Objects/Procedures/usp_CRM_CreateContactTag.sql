SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateContactTag') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContactTag
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContactTag] @Name VARCHAR(100)
	,@IsPredefined BIT
	,@IdAppUser INT
	,@IsRestricted BIT = 0
	,@IsCompany BIT = 0
	,@IsCompanySendOnly BIT = 0
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdTag INT
		,@ManageRestrictedTags BIT
		,@ManageCompanyTag BIT
		,@ManageCompanySendOnlyTag BIT

	SET @ManageRestrictedTags = dbo.[udf_IsUserAuthorized](@IdAppUser, 'manage-restricted-tag')

	SET @ManageCompanyTag = dbo.[udf_IsUserAuthorized](@IdAppUser, 'manage-company-tag')

	SET @ManageCompanySendOnlyTag = dbo.[udf_IsUserAuthorized](@IdAppUser, 'manage-company-send-only-tag')
	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_Tags WITH (NOLOCK)
			WHERE NAME = @Name
				AND (
					(IdAppUser = @IdAppUser)
					OR (
						IdAccountGroup = @IdAccountGroup
						AND IdAccount = @IdAccount
						AND IsCompany = 1
						)
					OR (
						IdAccountGroup = @IdAccountGroup
						AND IdAccount = @IdAccount
						AND IsPredefined = 1
						)
					OR (
						IdAccountGroup = @IdAccountGroup
						AND IdAccount = @IdAccount
						AND IsCompanySendOnly = 1
						)
					)
			)
	BEGIN
		INSERT INTO Configuration_Tags (
			NAME
			,IsPredefined
			,IdAccountGroup
			,IdAccount
			,IdAppUser
			,IsRestricted
			,IsCompany
			,IsCompanySendOnly
			,IdAccountHierarchy
			)
		SELECT @Name
			,@IsPredefined
			,@IdAccountGroup
			,@IdAccount
			,@IdAppUser
			,CASE 
				WHEN @ManageRestrictedTags = 1
					THEN @IsRestricted
				ELSE 0
				END
			,CASE
				WHEN @ManageCompanyTag = 1
					THEN @IsCompany
				ELSE 0
				END
			,CASE
				WHEN @ManageCompanySendOnlyTag = 1
					THEN @IsCompanySendOnly
				ELSE 0
				END
			,[dbo].[udf_CRM_GetAccountHierarchy](@IdAccountGroup, @IdAccount)

		SET @IdTag = SCOPE_IDENTITY()

		UPDATE Configuration_Tags
		SET [key] = Lower(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdTag))
		WHERE IdTag = @IdTag

		SELECT @IdTag AS IdTag
			,@Name AS NAME
			,@IsPredefined AS IsPredefined
			,@IsRestricted AS IsRestricted
			,@IsCompany AS IsCompany
			,@IsCompanySendOnly AS IsCompanySendOnly
			,0 AS NumberOfContacts
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateContactTag
	TO [crm]