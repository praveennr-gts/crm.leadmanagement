UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCalendarWidget', 'true')
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions WITH (NOLOCK)
		WHERE [Key] = 'view-calendar-widget'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	VALUES (
		'View Calendar Widget'
		,'view-calendar-widget'
		,'Settings Users'
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions WITH (NOLOCK)
		WHERE [Key] = 'view-calendar-widget'
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT IdRole
		,(
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'view-calendar-widget'
			)
	FROM Roles
END
GO