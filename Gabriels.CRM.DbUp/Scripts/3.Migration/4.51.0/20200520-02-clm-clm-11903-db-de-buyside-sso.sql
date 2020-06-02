IF NOT EXISTS(Select 1 FROM Configuration_EnvironmentVariable WHERE VariableName='BuysideSSOConfiguration')
Begin

Insert Into Configuration_EnvironmentVariable(VariableName,VariableValue)
Select 'BuysideSSOConfiguration',''

End

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableBuysideSSO', 'true')
WHERE IdAccountGroup =526 

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableBuysideSSO', 'false')
WHERE IdAccountGroup <>526 

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'buyside-sso'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		,IsRoleSpecific
		)
	SELECT 'Buyside SSO'
		,'buyside-sso'
		,'SSO'
		,1
END

GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'buyside-sso'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
AND R.IdWebsite = 526
AND R.RoleName = 'Default Agent'

