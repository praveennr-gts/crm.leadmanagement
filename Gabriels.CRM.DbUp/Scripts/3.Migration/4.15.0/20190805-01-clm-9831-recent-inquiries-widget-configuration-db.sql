IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE COLUMN_NAME = 'Configuration'
			AND TABLE_NAME = 'Configuration_Feature'
		)
BEGIN
	UPDATE Configuration_Feature
	SET Configuration = REPLACE(Configuration, '}', ',"enableRecentInquiriesWidget":true}')
	WHERE [configuration] NOT LIKE '%enableRecentInquiriesWidget%'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions WITH (NOLOCK)
		WHERE [Key] = 'view-recent-inquiries-widget'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	VALUES (
		'View Recent Inquiries Widget'
		,'view-recent-inquiries-widget'
		,'Settings Users'
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions WITH (NOLOCK)
		WHERE [Key] = 'view-recent-inquiries-widget'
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
			WHERE [Key] = 'view-recent-inquiries-widget'
			)
	FROM Roles
END
GO