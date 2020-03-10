UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableWidgetsStatsWidget', 'true')
FROM Configuration_Feature A


DECLARE @IdPermission INT

IF NOT EXISTS (
		SELECT *
		FROM [Permissions]
		WHERE [Key] LIKE '%view-widgets-stats-widget%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		)
	SELECT 'View Widgets Stats Widget'
		,'view-widgets-stats-widget'
		,'Settings Users'

	SET @IdPermission = SCOPE_IDENTITY()

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT IdRole
		,@IdPermission
	FROM Roles
END
