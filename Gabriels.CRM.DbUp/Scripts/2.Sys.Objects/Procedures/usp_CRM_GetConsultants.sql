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

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
	FROM AppUser_Contexts WITH (NOLOCK)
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
		, IdRecord AS IdAgent
		,A.FirstName + ' ' + A.LastName AS 'Name'
	FROM AppUser A WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	WHERE ISNULL(@IdAppUserContext, AC.IdAppUserContext) = AC.IdAppUserContext
		AND (
			1 = CASE 
				WHEN @Consultant_Permission IS NOT NULL
					THEN dbo.udf_IsUserAuthorizedByContext(AC.IdAppUserContext, @Consultant_Permission)
				ELSE CASE 
						WHEN dbo.udf_IsUserAuthorizedByContext(AC.IdAppUserContext, 'has-consultant-behavior') = 1
							OR dbo.udf_IsUserAuthorizedByContext(AC.IdAppUserContext, 'has-city-realty-consultant-behavior') = 1
							OR dbo.udf_IsUserAuthorizedByContext(AC.IdAppUserContext, 'has-clearing-center-consultant-behavior') = 1
							THEN 1
						END
				END
			)
		AND dbo.udf_CRM_GetPrimaryAccount(AC.IdAccountGroup, AC.IdAccount) = @IdAccount
		AND AC.IdAccountGroup = @IdAccountGroup
		AND A.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetConsultants
	TO [crm]