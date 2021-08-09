UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableAgentWebsiteManagement', 'true')
FROM Configuration_Feature A
WHERE IdAccountgroup = 618
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'manageAgentWebsite'
		)
BEGIN
	DECLARE @IdPermission INT

	INSERT INTO [Permissions] (
		[Key]
		,[PermissionName]
		,[Category]
		,IsRoleSpecific
		)
	SELECT 'manageagentwebsite'
		,'ManageAgentWebsite'
		,'Settings Users'
		,0

	SET @IdPermission = SCOPE_IDENTITY()

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT DISTINCT IdRole
		,@IdPermission
	FROM Roles
	WHERE Idwebsite = 618
		AND Rolename LIKE '%Agent%'
END
GO