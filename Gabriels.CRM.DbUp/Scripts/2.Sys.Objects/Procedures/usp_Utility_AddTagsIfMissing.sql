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

	SELECT @IsCompany = 1
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN RolePermissions RP WITH (NOLOCK) ON ACR.IdRole = RP.IdRole
	INNER JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = RP.IdPermission
	WHERE AC.IdAppUser = @IdAppUser
		AND P.[Key] = 'manage-company-tag'

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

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