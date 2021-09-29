
IF NOT EXISTS (
		SELECT *
		FROM Permissions
		WHERE [KEY] = 'view-user-guides'
		)
BEGIN
	INSERT INTO Permissions (
		[Key]
		,PermissionName
		,Category
		,IsRoleSpecific
		)
	SELECT 'view-user-guides'
		,'View User Guides'
		,'Settings Users'
		,0
END
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM ROLES R
INNER JOIN Permissions P ON P.[Key] = 'view-user-guides'
LEFT JOIN RolePermissions rp ON rp.IdRole = R.IdRole
	AND P.IdPermission = rp.IdPermission
WHERE IdWebsite = 618
	AND rp.IdPermission IS NULL
	AND R.RoleName IN (
		SELECT ROLENAME
		FROM ROLES
		WHERE IDWEBSITE = 618
		)
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableUserGuides', 'true')
FROM Configuration_Feature A
WHERE IdAccountGroup = 618
GO

