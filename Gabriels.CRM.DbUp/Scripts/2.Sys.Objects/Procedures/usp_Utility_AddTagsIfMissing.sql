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
		,@IsCompany INT
	DECLARE @TagIds TABLE (IdTag INT)

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
		,@IdAccountGroup = A.IdAccountGroup
		,@IsCompany = CASE WHEN CA.IdAgent IS NULL THEN 1 ELSE 0 END
	FROM AppUser A WITH(NOLOCK) LEFT JOIN Cache_Agent CA WITH(NOLOCK) ON A.IdRecord = CA.IdAgent AND A.IdAccount = CA.IdAccount AND A.IdAccountGroup = CA.IdAccountGroup
	WHERE A.IdAppUser = @IdAppUser	 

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
	LEFT JOIN Configuration_Tags CT ON T.[Value] = CT.[Name]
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
