DECLARE @IdPermission INT

IF NOT EXISTS (
		SELECT *
		FROM [Permissions]
		WHERE [Key] LIKE '%view-all-offices%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		)
	SELECT 'View All Offices'
		,'view-all-offices'
		,'Leads'

	SET @IdPermission = SCOPE_IDENTITY()

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT IdRole
		,@IdPermission
	FROM Roles
	WHERE RoleName = 'Master Admin'
END