SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAppUserRoles') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAppUserRoles
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAppUserRoles] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdWebsite INT
		,@RoleLevel INT = 0

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

	SELECT DISTINCT R.IdRole
		,R.RoleName
	FROM dbo.vw_AppUser_AppUserContexts AUC
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	INNER JOIN AppUser_Context_Roles AUCR WITH (NOLOCK) ON AUC.IdAppUserContext = AUCR.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON R.IdRole = AUCR.IdRole
	WHERE CP.IdWebsite = @IdWebsite
		AND AUC.Active = 'Y' AND AUC.DefaultContext = 1
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserRoles
	TO [crm]