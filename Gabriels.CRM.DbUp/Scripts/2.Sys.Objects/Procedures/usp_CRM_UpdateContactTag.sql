SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateContactTag') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateContactTag
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateContactTag] @Name VARCHAR(100)
	,@IsPredefined BIT
	,@IdAppUser INT
	,@IdTag INT
	,@IsRestricted BIT = NULL
	,@IsCompany BIT = 0
	,@IsCompanySendOnly BIT = 0
AS
BEGIN
	IF (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-predefined-tag') = 1)
		AND (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-company-tag') = 1)
		AND (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-company-send-only-tag') = 1)
		UPDATE Configuration_Tags
		SET NAME = @Name
			,IsPredefined = @IsPredefined
			,IsCompany = @IsCompany
			,IsRestricted = ISNULL(@IsRestricted, IsRestricted)
			,IsCompanySendOnly = ISNULL(@IsCompanySendOnly, IsCompanySendOnly)
			,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
		WHERE IdTag = @IdTag
	ELSE IF (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-company-tag') = 1)
		UPDATE Configuration_Tags
		SET NAME = @Name
			,IsCompany = @IsCompany
			,IsRestricted = ISNULL(@IsRestricted, IsRestricted)
			,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
		WHERE IdTag = @IdTag
	ELSE IF (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-predefined-tag') = 1)
		UPDATE Configuration_Tags
		SET NAME = @Name
			,IsPredefined = @IsPredefined
			,IsRestricted = ISNULL(@IsRestricted, IsRestricted)
			,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
		WHERE IdTag = @IdTag
	ELSE IF (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-company-send-only-tag') = 1)
		UPDATE Configuration_Tags
		SET NAME = @Name
			,IsPredefined = @IsPredefined
			,IsCompanySendOnly = ISNULL(@IsCompanySendOnly, IsCompanySendOnly)
			,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
		WHERE IdTag = @IdTag
	ELSE IF (dbo.udf_IsUserAuthorized(@IdAppUser, 'add-edit-tags') = 1)
		UPDATE Configuration_Tags
		SET NAME = @Name
			,[key] = Lower(dbo.[fn_GenerateSlug](@Name) + '-' + convert(VARCHAR, IdTag))
		WHERE IdTag = @IdTag
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateContactTag
	TO [crm]