SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetAppUserContexts] @IdAppUser INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @WebsiteAccountHierarchy NVARCHAR(200)
		,@ManagerContextExists INT

	SELECT c.IdAppUserContext
		,c.IdAppUser
		,c.IdAccountGroup
		,c.IdAccount
		,c.AccountHierarchy
		,c.IdAgent
		,r.RoleName + ' - ' + c.Name AS Name
		,c.IsDefault
		,c.Dashboard
		,r.IdRole Roles_IdRole
		,r.RoleName Roles_RoleName
		,p.IdPermission Roles_Permissions_IdPermission
		,p.[Key] Roles_Permissions_Key
		,p.PermissionName Roles_Permissions_PermissionName
		,p.Category Roles_Permissions_Category
		,CASE 
			WHEN r.RoleName = 'Team Leader'
				THEN 1
			ELSE 0
			END AS IsTeamLeader
		,c.IsActive
	FROM AppUser_Contexts c WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles cr WITH (NOLOCK) ON c.IdAppUserContext = cr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON cr.IdRole = r.IdRole
	INNER JOIN RolePermissions rp WITH (NOLOCK) ON r.IdRole = rp.IdRole
	INNER JOIN Permissions p WITH (NOLOCK) ON rp.IdPermission = p.IdPermission
	WHERE c.IdAppUser = @IdAppUser

	SELECT @WebsiteAccountHierarchy = CA.AccountHierarchy
	FROM dbo.AppUser_Contexts AC
	INNER JOIN dbo.Cache_ParentAccounts CP ON AC.IdAccountGroup = CP.IdAccountGroup
		AND AC.IdAccount = CP.IdAccount
	INNER JOIN dbo.Cache_Websites_AccountHierarchy CA ON CP.IdWebsite = CA.IdWebsite
	WHERE AC.IsDefault = 1
		AND AC.IdAppUser = @IdAppUser;

	IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
				AND RecordType = 3
			)
		SET @ManagerContextExists = 1;

	WITH CteContexts
	AS (
		SELECT AC.IdAppUserContext
			,AC.IdAccountGroup
			,AC.IdAccount
			,AC.AccountHierarchy
		FROM AppUser_Contexts AC WITH (NOLOCK)
		WHERE AC.IdAppUser = @IdAppUser
		
		UNION
		
		SELECT AC.IdAppUserContext
			,AC.IdAccountGroup
			,AC.IdAccount
			,CASE 
				WHEN @ManagerContextExists = 1
					THEN AccountHierarchy
				ELSE @WebsiteAccountHierarchy
				END
		FROM AppUser_Contexts AC WITH (NOLOCK)
		WHERE AC.IdAppUser = @IdAppUser
			AND AC.RecordType = 2
		)
	SELECT DISTINCT c1.IdAppUserContext
		,c2.IdAccountGroup
		,c2.IdAccount
		,c2.AccountHierarchy
	FROM CteContexts c1
	CROSS JOIN CteContexts c2
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserContexts
	TO [crm]