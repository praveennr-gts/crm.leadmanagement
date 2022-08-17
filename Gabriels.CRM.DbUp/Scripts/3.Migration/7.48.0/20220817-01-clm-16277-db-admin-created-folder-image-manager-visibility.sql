UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableFileSharing', 'true')
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'file-sharing'
		)
BEGIN
	INSERT INTO Permissions (
		[Key]
		,PermissionName
		,Category
		)
	VALUES (
		'file-sharing'
		,'File Sharing'
		,'Business Documents'
		)
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'file-sharing'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.RoleName IN (
		'Admin - General Manager'
		,'Assistant Administrator'
		,'Asst Admin'
		,'Company - Admin'
		,'Master Admin'
		,'Office - Admin'
		,'Office Manager'
		,'Marketing Manager'
		,'Region - Admin'
		,'Marketing Admin'
		,'Master Administrator'
		,'Region Admin'
		,'Office Manager - Marketing'
		)
	AND RP.IdRole IS NULL
GO

UPDATE File_Public
SET IsShared = 0
GO

UPDATE File_Public
SET IsShared = 1
WHERE idaccountgroup IN (
		526
		,170
		)
	AND Active = 'Y'
	AND IdAgent = ''
	AND IdFileType IN (
		10
		,20
		)
	AND IdAccount <> 82278
GO

UPDATE File_Public
SET IsShared = 1
WHERE idaccountgroup NOT IN (
		526
		,170
		)
	AND Active = 'Y'
	AND IdAgent = ''
	AND IdFileType IN (
		10
		,20
		)
	AND Tag <> 'template_studio'
GO

UPDATE File_Public
SET IsShared = 0
WHERE IdAccountGroup = 10
	AND IdAccount = 83246
	AND Active = 'Y'
	AND IdAgent = ''
	AND Tag <> 'company'
	AND IdFileType IN (
		10
		,20
		)
GO

UPDATE File_Public
SET IsShared = 1
WHERE idaccountgroup = 170
	AND IdAccount = 82278
	AND Active = 'Y'
	AND IdAgent = ''
	AND IdFileType IN (
		10
		,20
		)
	AND Tag <> 'template_studio'
GO
