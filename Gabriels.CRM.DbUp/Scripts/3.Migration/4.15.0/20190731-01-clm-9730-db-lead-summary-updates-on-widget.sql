UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableLeadSummaryWidget', 'true')
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions WITH (NOLOCK)
		WHERE [Key] = 'view-lead-summary-widget'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	VALUES (
		'View Lead Summary Widget'
		,'view-lead-summary-widget'
		,'Settings Users'
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions WITH (NOLOCK)
		WHERE [Key] = 'view-lead-summary-widget'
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
			WHERE [Key] = 'view-lead-summary-widget'
			)
	FROM Roles
END
GO

