SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAppUserContexts') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAppUserContexts
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAppUserContexts] @IdAppUser INT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT c.IdAppUserContext
		,c.IdAppUser		
		,c.IdAgent
		,r.RoleName+' - '+c.Name AS Name
		,c.IsDefault
		,c.Dashboard
		,r.IdRole Roles_IdRole
		,r.RoleName Roles_RoleName
		,p.IdPermission Roles_Permissions_IdPermission
		,p.[Key] Roles_Permissions_Key
		,p.PermissionName Roles_Permissions_PermissionName
		,p.Category Roles_Permissions_Category
		,CASE WHEN r.RoleName = 'Team Leader' THEN 1 ELSE 0 END AS IsTeamLeader
		,c.IsActive
	FROM AppUser_Contexts c WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles cr WITH (NOLOCK) ON c.IdAppUserContext = cr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON cr.IdRole = r.IdRole
	INNER JOIN RolePermissions rp WITH (NOLOCK) ON r.IdRole = rp.IdRole
	INNER JOIN Permissions p WITH (NOLOCK) ON rp.IdPermission = p.IdPermission
	WHERE c.IdAppUser = @IdAppUser

	SELECT AC.IdAppUserContext
		,AA.IdAccountGroup
		,AA.IdAccount		
		,AA.AccountHierarchy
	FROM AppUser_Contexts AC WITH (NOLOCK)
	LEFT JOIN AppUser_Contexts_Accounts AA WITH (NOLOCK) ON AC.IdAppUserContext = AA.IdAppUserContext
	WHERE AC.IdAppUser = @IdAppUser
END


GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserContexts
	TO [crm]