SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateContactTag') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContactTag
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContactTag] @Name VARCHAR(100)
	,@IsPredefined BIT
	,@IdAppUserContext INT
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
		,@IdAppuser INT
		,@Key varchar(200)

	SET @IdAppuser  = (SELECT IdAppuser FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)

	SET @ManageRestrictedTags = dbo.[udf_IsUserAuthorizedByContext](@IdAppUserContext, 'manage-restricted-tag')

	SET @ManageCompanyTag = dbo.[udf_IsUserAuthorizedByContext](@IdAppUserContext, 'manage-company-tag')

	SET @ManageCompanySendOnlyTag = dbo.[udf_IsUserAuthorizedByContext](@IdAppUserContext, 'manage-company-send-only-tag')

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM dbo.AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext  = @IdAppUserContext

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
			,AccountHierarchy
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

		SELECT TOP 1 @Key = Lower(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdTag)) FROM Configuration_Tags WHERE IdTag = @IdTag

		UPDATE Configuration_Tags
		SET [key] = @Key
		WHERE IdTag = @IdTag

		SELECT @IdTag AS IdTag
			,@Name AS NAME
			,@Key AS [Key]
			,@IsPredefined AS IsPredefined
			,@IsRestricted AS IsRestricted
			,@IsCompany AS IsCompany
			,@IsCompanySendOnly AS IsCompanySendOnly
			,0 AS NumberOfContacts
	END
END
GO
GRANT EXECUTE ON [dbo].[usp_CRM_CreateContactTag] TO [crm]
GO
