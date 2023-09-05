SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CanLoginAs] @CurrentIdAppUser INT
	,@IdAppUser INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@UserIdRole INT
		,@LoginAsIdRole INT
		,@AuthorizeLoginAs BIT = 0
		,@UserRoleLevel INT = NULL
		,@LoginAsRoleLevel INT = NULL

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @CurrentIdAppUser
		AND ActiveContext = 1

	SELECT @AuthorizeLoginAs = CASE 
			WHEN dbo.udf_CRM_GetConfigurationInfoKeyValue(CF.[Configuration], 'enableAgentAuthorizedLogInAs') = 'true'
				THEN 1
			END
	FROM dbo.Configuration_Feature CF WITH (NOLOCK)
	LEFT JOIN dbo.Cache_ParentAccounts CP ON CP.IdAccountGroup = @IdAccountGroup
		AND CP.IdAccount = @IdAccount
	LEFT JOIN dbo.Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON CW.IdWebsite = CP.IdWebsite
	WHERE CF.IdAccountGroup = @IdAccountGroup
		AND (
			CF.IdAccount = CW.IdAccountPrimary
			OR (
				CF.IdAccount = 0
				AND CW.IdWebsite IS NULL
				)
			)

	SELECT @LoginAsIdRole = ACR.IdRole
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	WHERE AC.IdAppUser = @IdAppUser
		AND AC.IsActive = 1

	SELECT @UserIdRole = ACR.IdRole
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	WHERE AC.IdAppUser = @CurrentIdAppUser
		AND AC.IsDefault = 1

	IF (@AuthorizeLoginAs = 1)
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.Configuration_LoginAs
				WHERE UserIdRole = @UserIdRole
					AND LoginAsIdRole = @LoginAsIdRole
					AND DisableAuthorizeLoginAs = 1
				)
		BEGIN
			SELECT 0

			RETURN
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.Configuration_LoginAs
				WHERE UserIdRole = @UserIdRole
					AND LoginAsIdRole = @LoginAsIdRole
					AND CheckAuthorizeLoginAs = 1
					AND '%,' + AllowedUsers + ',%' NOT LIKE '%,' + Convert(VARCHAR, @CurrentIdAppUser) + ',%'
				)
		BEGIN
			IF EXISTS (
					SELECT TOP 1 1
					FROM AppUser WITH (NOLOCK)
					WHERE IdAppUser = @IdAppUser
						AND ISNULL(AuthorizeLoginAs, 0) = 0
					)
			BEGIN
				SELECT 0 AS Result

				RETURN
			END
			ELSE
			BEGIN
				SELECT 1 AS Result

				RETURN
			END
		END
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
	WHERE c.IdAppUser = @IdAppUser
		AND p.IsRoleSpecific = 0
		AND c.IsDefault = 1

	SELECT p.idpermission
		,p.PermissionName
	INTO #CurrentUser
	FROM AppUser_Contexts c WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles cr WITH (NOLOCK) ON c.IdAppUserContext = cr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON cr.IdRole = r.IdRole
	INNER JOIN RolePermissions rp WITH (NOLOCK) ON r.IdRole = rp.IdRole
	INNER JOIN Permissions p WITH (NOLOCK) ON rp.IdPermission = p.IdPermission
	WHERE c.IdAppUser = @CurrentIdAppUser
		AND p.IsRoleSpecific = 0
		AND c.IsActive = 1

	SELECT @CurrentUserIdRecord = RecordType
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUser = @CurrentIdAppUser
		AND IsActive = 1

	SELECT @NewUserIdRecord = RecordType
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND IsDefault = 1

	SELECT @UserRoleLevel = RoleLevel
	FROM Roles
	WHERE IdRole = @UserIdRole

	SELECT @LoginAsRoleLevel = RoleLevel
	FROM Roles
	WHERE IdRole = @LoginAsIdRole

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
		OR (
			@UserRoleLevel IS NOT NULL
			AND @LoginAsRoleLevel IS NOT NULL
			AND @UserRoleLevel > @LoginAsRoleLevel
			)
		SELECT 1 AS Result
	ELSE
		SELECT 0 AS Result
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_CanLoginAs
	TO [crm]
	