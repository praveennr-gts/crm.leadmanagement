IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'FreeSubscriptionAgent'
		)
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'FreeSubscriptionAgent'
		,618

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'AgentWebsiteSubscriptionAgent'
		)
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'AgentWebsiteSubscriptionAgent'
		,618

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'FullVelocitySubscriptionAgent'
		)
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'FullVelocitySubscriptionAgent'
		,618
		
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-quicksearch-button'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View QuickSearch Button'
		,'view-quicksearch-button'
		,'QuickSearch'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-calendar-button'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Calendar Button'
		,'view-calendar-button'
		,'Calendar'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-context-menuitem'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Context MenuItem'
		,'view-context-menuitem'
		,'User Profile'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-profile-goals'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Profile Goals'
		,'view-profile-goals'
		,'User Profile'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-profile-settings'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Profile Settings'
		,'view-profile-settings'
		,'User Profile'
		
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
LEFT JOIN Permissions P ON P.[Key] = 'view-mylisting'
WHERE R.IdWebsite = 618
	AND R.RoleName = 'FreeSubscriptionAgent'
	AND RP.IdRole IS NULL
	
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
LEFT JOIN Permissions P ON P.[Key] = 'view-mylisting'
WHERE R.IdWebsite = 618
	AND R.RoleName = 'AgentWebsiteSubscriptionAgent'
	AND RP.IdRole IS NULL
	
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
LEFT JOIN Permissions P ON 1 = 1
LEFT JOIN (
	SELECT IdPermission
	FROM RolePermissions a
	INNER JOIN Roles b ON a.IdRole = b.IdRole
	WHERE b.IdWebsite = 0
		AND b.RoleName = 'Default Agent'
	) P1 ON P.IdPermission = P1.IdPermission
WHERE R.IdWebsite = 618
	AND R.RoleName = 'FullVelocitySubscriptionAgent '
	AND RP.IdRole IS NULL
	AND P1.IdPermission IS NOT NULL
	
DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-quicksearch-button'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE R.RoleName NOT IN (
		'FreeSubscriptionAgent'
		,'AgentWebsiteSubscriptionAgent'
		)
	AND RP.IdRole IS NULL

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-calendar-button'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE R.RoleName NOT IN (
		'FreeSubscriptionAgent'
		,'AgentWebsiteSubscriptionAgent'
		)
	AND RP.IdRole IS NULL

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-context-menuitem'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE R.RoleName NOT IN (
		'FreeSubscriptionAgent'
		,'AgentWebsiteSubscriptionAgent'
		)
	AND RP.IdRole IS NULL

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-profile-goals'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE R.RoleName NOT IN (
		'FreeSubscriptionAgent'
		,'AgentWebsiteSubscriptionAgent'
		)
	AND RP.IdRole IS NULL

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-profile-settings'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE R.RoleName NOT IN (
		'FreeSubscriptionAgent'
		,'AgentWebsiteSubscriptionAgent'
		)
	AND RP.IdRole IS NULL
	
UPDATE Configuration_Feature
SET Configuration = REPLACE(Configuration, ',"enableAgentProfile":true,', ',')
WHERE IdAccountGroup = 618

UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableSignUp', 'true')
WHERE IdAccountGroup = 618

	
