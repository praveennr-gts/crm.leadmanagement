SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CanLoginAs') IS NOT NULL
	DROP PROCEDURE usp_CRM_CanLoginAs
GO

CREATE PROCEDURE [dbo].[usp_CRM_CanLoginAs] @CurrentIdAppUser INT
	,@IdAppUser INT
AS
BEGIN

	IF EXISTS(SELECT TOP 1 1 FROM AppUser WITH(NOLOCK) WHERE IdAppUser = @IdAppUser AND AuthorizeLoginAs = 0)
	BEGIN

	SELECT 0 AS Result 
	RETURN

	END
	
	DECLARE @CurrentUserIdRecord INT
		,@NewUserIdRecord INT

	SELECT p.idpermission
		,p.PermissionName
	INTO #NewUser
	FROM AppUser_Contexts c WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles cr WITH (NOLOCK) ON c.IdAppUserContext = cr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON cr.IdRole = r.IdRole
	INNER JOIN RolePermissions rp WITH (NOLOCK) ON r.IdRole = rp.IdRole
	INNER JOIN Permissions p WITH (NOLOCK) ON rp.IdPermission = p.IdPermission
	WHERE c.IdAppUser = @IdAppUser AND p.IsRoleSpecific = 0

	SELECT p.idpermission
		,p.PermissionName
	INTO #CurrentUser
	FROM AppUser_Contexts c WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles cr WITH (NOLOCK) ON c.IdAppUserContext = cr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON cr.IdRole = r.IdRole
	INNER JOIN RolePermissions rp WITH (NOLOCK) ON r.IdRole = rp.IdRole
	INNER JOIN Permissions p WITH (NOLOCK) ON rp.IdPermission = p.IdPermission
	WHERE c.IdAppUser = @CurrentIdAppUser AND p.IsRoleSpecific = 0

	SELECT @CurrentUserIdRecord = RecordType
	FROM Appuser WITH (NOLOCK)
	WHERE IdAppUser = @CurrentIdAppUser

	SELECT @NewUserIdRecord = RecordType
	FROM Appuser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	IF NOT EXISTS (
			SELECT a.idpermission
				,b.PermissionName
			FROM #NewUser a
			LEFT JOIN #CurrentUser b ON a.IdPermission = b.IdPermission
			WHERE b.PermissionName IS NULL
			)
		OR (
			@CurrentUserIdRecord IN (
				3
				,4
				)
			AND @NewUserIdRecord < 3
			)
		SELECT 1 AS Result
	ELSE
		SELECT 0 AS Result
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_CanLoginAs
	TO [crm]