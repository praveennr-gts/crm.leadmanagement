SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_AddTagsIfMissing') IS NOT NULL
	DROP PROCEDURE usp_Utility_AddTagsIfMissing
GO

CREATE PROCEDURE [dbo].[usp_Utility_AddTagsIfMissing] @IdAppUser INT
	,@Tags nvarchartvp READONLY
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IsCompany INT = 0
	DECLARE @TagIds TABLE (IdTag INT)

	SET @IsCompany = [dbo].[udf_IsUserAuthorized](@IdAppUser, 'manage-company-tag')

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	INSERT INTO Configuration_Tags (
		[Name]
		,IsPredefined
		,IdAccountGroup
		,IdAccount
		,IdAppUser
		,IsCompany
		)
	OUTPUT INSERTED.IdTag
	INTO @TagIds
	SELECT T.[Value]
		,0
		,@IdAccountGroup
		,@IdAccount
		,@IdAppUser
		,@IsCompany
	FROM @Tags T
	LEFT JOIN Configuration_Tags CT WITH (NOLOCK) ON T.[Value] = CT.[Name]
		AND CT.IdAccountGroup = @IdAccountGroup
		AND (
			CT.IdAccount = @IdAccount
			OR CT.IdAccount = 0
			OR @IdAccount = 0
			)
		AND (
			ISNULL(CT.IdAppUser, '') = ISNULL(@IdAppUser, '')
			OR CT.IsCompany = 1
			OR CT.IsPredefined = 1
			OR CT.IsCompanySendOnly = 1
			)
	WHERE CT.[Name] IS NULL

	UPDATE CT
	SET CT.[Key] = LOWER(dbo.[fn_GenerateSlug]([Name]) + '-' + CONVERT(VARCHAR, CT.IdTag))
	FROM Configuration_Tags CT
	INNER JOIN @TagIds T ON T.IdTag = CT.IdTag
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_AddTagsIfMissing
	TO [crm]