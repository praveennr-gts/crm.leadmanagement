IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Consultant'
			AND P.[Key] = 'upload-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'City Realty Consultant'
		AND P.[Key] = 'upload-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Manager'
			AND P.[Key] = 'upload-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'City Realty Manager'
		AND P.[Key] = 'upload-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'E-team member'
			AND P.[Key] = 'upload-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'E-team member'
		AND P.[Key] = 'upload-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Consultant'
			AND P.[Key] = 'view-download-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'City Realty Consultant'
		AND P.[Key] = 'view-download-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Manager'
			AND P.[Key] = 'view-download-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'City Realty Manager'
		AND P.[Key] = 'view-download-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'E-team member'
			AND P.[Key] = 'view-download-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'E-team member'
		AND P.[Key] = 'view-download-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Consultant'
			AND P.[Key] = 'delete-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'City Realty Consultant'
		AND P.[Key] = 'delete-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Manager'
			AND P.[Key] = 'delete-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'City Realty Manager'
		AND P.[Key] = 'delete-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'E-team member'
			AND P.[Key] = 'delete-documents'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'E-team member'
		AND P.[Key] = 'delete-documents'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM AppUser AU
		INNER JOIN AppUser_Contexts AC ON AU.IdAppUser = AC.IdAppUser
		INNER JOIN AppUser_Context_Roles ACR ON ACR.IdAppUserContext = AC.IdAppUserContext
		INNER JOIN Roles R ON R.IdRole = ACR.IdRole
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'E-team member'
			AND AU.IdAccountGroup = 526
			AND AU.FirstName = 'Kevin'
			AND AU.LastName = 'Thomas'
		)
	INSERT INTO AppUser_Context_Roles (
		IdAppUserContext
		,IdRole
		)
	SELECT AC.IdAppUserContext
		,R.IdRole
	FROM AppUser AU
	INNER JOIN AppUser_Contexts AC ON AU.IdAppUser = AC.IdAppUser
	INNER JOIN Roles R ON R.IdWebsite = 526
		AND R.RoleName = 'E-team member'
	WHERE AU.IdAccountGroup = 526
		AND AU.FirstName = 'Kevin'
		AND AU.LastName = 'Thomas'
GO