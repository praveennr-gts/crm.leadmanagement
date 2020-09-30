SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateContactTag') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContactTag
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateContactTag] @Name VARCHAR(100)
	,@IsPredefined BIT
	,@IdAppUserContext INT
	,@IdTag INT
	,@IsRestricted BIT = NULL
	,@IsCompany BIT = 0
	,@IsCompanySendOnly BIT = 0
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@Duplicated_IdTag INT = NULL
		,@Data VARCHAR(MAX)
		,@IdAppUser INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAppUser = IdAppUser
	FROM dbo.AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUserContext

	SELECT @Duplicated_IdTag = IdTag
	FROM dbo.Configuration_Tags WITH (NOLOCK)
	WHERE [NAME] = @Name
		AND IdTag != @IdTag
		AND (
			(IdAppUser = @IdAppUser)
			OR (
				(
					IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					)
				AND (
					IsCompany = 1
					OR IsPredefined = 1
					OR IsCompanySendOnly = 1
					)
				)
			)

	IF (@Duplicated_IdTag IS NULL)
	BEGIN
		SET @Data = (SELECT IdTag, Name, IsPredefined, IdAccountGroup,IdAccount, IdAppUser, IsCompany, IsCompanySendOnly, IsRestricted
	                FROM Configuration_Tags
               		WHERE IdTag = @IdTag
               		FOR XML AUTO)

		EXEC [usp_CRM_Admin_ChangeTrackingEvents] @IdAppUser = @IdAppUser
			,@TableName = 'Configuration_Tags'
			,@IdTag = @IdTag
			,@Data = @Data
			,@Action = 'Update'

		IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'manage-predefined-tag') = 1)
			AND (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'manage-company-tag') = 1)
			AND (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'manage-company-send-only-tag') = 1)
			UPDATE Configuration_Tags
			SET NAME = @Name
				,IsPredefined = @IsPredefined
				,IsCompany = @IsCompany
				,IsRestricted = ISNULL(@IsRestricted, IsRestricted)
				,IsCompanySendOnly = ISNULL(@IsCompanySendOnly, IsCompanySendOnly)
				,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
			WHERE IdTag = @IdTag
		ELSE IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'manage-company-tag') = 1)
			UPDATE Configuration_Tags
			SET NAME = @Name
				,IsCompany = @IsCompany
				,IsRestricted = ISNULL(@IsRestricted, IsRestricted)
				,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
			WHERE IdTag = @IdTag
		ELSE IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'manage-predefined-tag') = 1)
			UPDATE Configuration_Tags
			SET NAME = @Name
				,IsPredefined = @IsPredefined
				,IsRestricted = ISNULL(@IsRestricted, IsRestricted)
				,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
			WHERE IdTag = @IdTag
		ELSE IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'manage-company-send-only-tag') = 1)
			UPDATE Configuration_Tags
			SET NAME = @Name
				,IsPredefined = @IsPredefined
				,IsCompanySendOnly = ISNULL(@IsCompanySendOnly, IsCompanySendOnly)
				,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
			WHERE IdTag = @IdTag
		ELSE IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'add-edit-tags') = 1)
			UPDATE Configuration_Tags
			SET NAME = @Name
				,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
			WHERE IdTag = @IdTag

		SELECT @IdTag AS IdTag
			,'Updated Tag : ' + @Name AS [Message]
			,0 AS IsDuplicate
	END
	ELSE
	BEGIN
		SELECT @Duplicated_IdTag AS IdTag
			,'Duplicated Tag : ' + @Name AS [Message]
			,1 AS IsDuplicate
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateContactTag
	TO [crm]