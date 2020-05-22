SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetConsultants') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetConsultants
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetConsultants] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@Consultant_Permission NVARCHAR(100) = NULL
		,@AccountHierarchy NVARCHAR(400)

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(AC.IdAccountGroup, AC.IdAccount)
		,@IdAccountGroup = AC.IdAccountGroup
		,@AccountHierarchy = A.AccountHierarchy
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser A WITH (NOLOCK) ON AC.IdAppUser = A.IdAppUser
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @Consultant_Permission = CASE 
			WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1
				THEN 'has-city-realty-consultant-behavior'
			ELSE CASE 
					WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1
						THEN 'has-clearing-center-consultant-behavior'
					END
			END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM AppUser_Context_Roles ACR WITH (NOLOCK)
			INNER JOIN RolePermissions RP WITH (NOLOCK) ON ACR.IdRole = RP.IdRole
			INNER JOIN [Permissions] P WITH (NOLOCK) ON RP.IdPermission = P.IdPermission
			WHERE ACR.IdAppUserContext = @IdAppUserContext
				AND P.[Key] IN (
					'has-consultant-behavior'
					,'has-city-realty-consultant-behavior'
					,'has-clearing-center-consultant-behavior'
					)
			)
	BEGIN
		SELECT @IdAppUserContext = NULL
	END

	SELECT A.IdAppUser
		,IdRecord AS IdAgent
		,A.FirstName + ' ' + A.LastName AS 'Name'
	FROM AppUser A WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN RolePermissions RP WITH (NOLOCK) ON ACR.IdRole = RP.IdRole
	INNER JOIN [Permissions] P WITH (NOLOCK) ON RP.IdPermission = P.IdPermission
	WHERE ISNULL(@IdAppUserContext, AC.IdAppUserContext) = AC.IdAppUserContext
		AND (
			(
				P.[Key] = @Consultant_Permission
				AND @Consultant_Permission IS NOT NULL
				)
			OR (
				P.[Key] IN (
					'has-consultant-behavior'
					,'has-city-realty-consultant-behavior'
					,'has-clearing-center-consultant-behavior'
					)
				AND @Consultant_Permission IS NULL
				)
			)
		AND (
			dbo.udf_CRM_GetPrimaryAccount(AC.IdAccountGroup, AC.IdAccount) = @IdAccount
			OR @AccountHierarchy LIKE A.AccountHierarchy + '%'
			)
		AND AC.IdAccountGroup = @IdAccountGroup
		AND A.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetConsultants
	TO [crm]