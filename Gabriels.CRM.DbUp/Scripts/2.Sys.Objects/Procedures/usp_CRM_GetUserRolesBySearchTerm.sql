SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetUserRolesBySearchTerm') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetUserRolesBySearchTerm
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetUserRolesBySearchTerm] @IdWebsite INT
	,@SearchTerm VARCHAR(30) = NULL
	,@ResultCount INT = 20
AS
BEGIN
	SELECT DISTINCT TOP (@ResultCount) R.IdRole
		,R.RoleName AS Name
	FROM AppUser AU
	INNER JOIN AppUser_Contexts AUC WITH (NOLOCK) ON AU.IdAppUser = AUC.IdAppUser
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	INNER JOIN AppUser_Context_Roles AUCR WITH (NOLOCK) ON AUC.IdAppUserContext = AUCR.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON R.IdRole = AUCR.IdRole
	WHERE CP.IdWebsite = @IdWebsite
		AND AU.Active = 'Y'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR R.RoleName LIKE '%' + @SearchTerm + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetUserRolesBySearchTerm
	TO [crm]