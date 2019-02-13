IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Roles]
		WHERE RoleName = 'DE Clearing Center Consultant'
			AND IdWebsite = 526
		)
	INSERT INTO dbo.Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'DE Clearing Center Consultant'
		,526
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'assign-contact-with-agent'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Assign Contact With Agent'
		,'assign-contact-with-agent'
		,'Contact'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'assign-contact-with-city-realty-consultant'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Assign Contact With City Realty Consultant'
		,'assign-contact-with-city-realty-consultant'
		,'Contact'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.Category IN (
		'Leads'
		,'Contact'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName = 'DE Clearing Center Consultant'
	AND R.IdWebsite = 526
	AND P.[Key] NOT IN ('assign-contact-with-clearing-center-consultant')
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'assign-contact-with-clearing-center-consultant'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Assign Contact With Clearing Center Consultant'
		,'assign-contact-with-clearing-center-consultant'
		,'Contact'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.Category IN (
		'Leads'
		,'Contact'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName IN (
		'E-team member'
		,'Master Admin'
		)
	AND R.IdWebsite = 526
	AND P.[Key] IN (
		'assign-contact-with-clearing-center-consultant'
		,'assign-contact-with-city-realty-consultant'
		,'assign-contact-with-agent'
		)
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Roles]
		WHERE RoleName = 'DE City Realty Consultant'
			AND IdWebsite = 526
		)
	INSERT INTO dbo.Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'DE City Realty Consultant'
		,526
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.Category IN (
		'Leads'
		,'Contact'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName IN ('DE City Realty Consultant')
	AND R.IdWebsite = 526
	AND P.[Key] NOT IN (
		'assign-contact-with-clearing-center-consultant'
		,'assign-contact-with-city-realty-consultant'
		)
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.Category IN (
		'Leads'
		,'Contact'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName IN ('City Realty Manager')
	AND R.IdWebsite = 526
	AND P.[Key] IN (
		'assign-contact-with-agent'
		,'assign-contact-with-city-realty-consultant'
		)
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactSecondaryOwners
		WHERE AssignmentType = 'clearing-center'
			AND IdWebsite = 526
		)
	INSERT INTO Configuration_ContactSecondaryOwners (
		IdWebsite
		,AssignmentType
		,IdRole
		)
	SELECT 526
		,'clearing-center'
		,R.IdRole
	FROM Roles
	WHERE IdWebsite = 526
		AND RoleName = 'DE Clearing Center Consultant'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactSecondaryOwners
		WHERE AssignmentType = 'city-realty'
			AND IdWebsite = 526
		)
	INSERT INTO Configuration_ContactSecondaryOwners (
		IdWebsite
		,AssignmentType
		,IdRole
		)
	SELECT 526
		,'city-realty'
		,R.IdRole
	FROM Roles R
	WHERE IdWebsite = 526
		AND RoleName = 'DE City Realty Consultant'
GO

UPDATE AC
SET AC.Name = R.RoleName
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
INNER JOIN Roles R ON R.RoleName = 'DE City Realty Consultant'
WHERE A.IdAccountGroup = 526
	AND R.IdWebsite = 526
	AND A.Email = 'alex.brown@elliman.com'
GO

UPDATE AR
SET AR.IdRole = R.IdRole
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles AR ON AR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
INNER JOIN Roles R ON R.RoleName = 'DE City Realty Consultant'
WHERE A.IdAccountGroup = 526
	AND R.IdWebsite = 526
	AND A.Email = 'alex.brown@elliman.com'
GO

UPDATE AC
SET AC.Name = R.RoleName
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
INNER JOIN Roles R ON R.RoleName = 'E-team member'
WHERE A.IdAccountGroup = 526
	AND R.IdWebsite = 526
	AND A.Email = 'kevin.thomas@elliman.com'
GO

UPDATE AR
SET AR.IdRole = R.IdRole
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles AR ON AR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
INNER JOIN Roles R ON R.RoleName = 'E-team member'
WHERE A.IdAccountGroup = 526
	AND R.IdWebsite = 526
	AND A.Email = 'kevin.thomas@elliman.com'
GO

UPDATE AC
SET AC.Name = R.RoleName
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
INNER JOIN Roles R ON R.RoleName = 'City Realty Manager'
WHERE A.IdAccountGroup = 526
	AND R.IdWebsite = 526
	AND A.Email = 'cindy.algarin@elliman.com'
GO

UPDATE AR
SET AR.IdRole = R.IdRole
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles AR ON AR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
INNER JOIN Roles R ON R.RoleName = 'City Realty Manager'
WHERE A.IdAccountGroup = 526
	AND R.IdWebsite = 526
	AND A.Email = 'cindy.algarin@elliman.com'
GO

UPDATE AC
SET AC.Name = R.RoleName
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
INNER JOIN Roles R ON R.RoleName = 'DE Clearing Center Consultant'
WHERE A.IdAccountGroup = 526
	AND R.IdWebsite = 526
	AND A.Email = 'jeffrey.hummel@elliman.com'
GO

UPDATE AR
SET AR.IdRole = R.IdRole
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles AR ON AR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
INNER JOIN Roles R ON R.RoleName = 'DE Clearing Center Consultant'
WHERE A.IdAccountGroup = 526
	AND R.IdWebsite = 526
	AND A.Email = 'jeffrey.hummel@elliman.com'
GO
