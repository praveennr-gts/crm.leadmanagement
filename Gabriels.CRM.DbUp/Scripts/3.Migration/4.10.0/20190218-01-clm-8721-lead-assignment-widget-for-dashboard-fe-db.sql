UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableLeadAssignmentWidget', 'true')
FROM Configuration_Feature A
WHERE IdAccountGroup = 526

DECLARE @IdPermission INT
	,@ETeamIdRole INT

IF NOT EXISTS (
		SELECT *
		FROM [Permissions]
		WHERE [Key] LIKE '%view-lead-assignment-widget%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		)
	SELECT 'View Lead Assignment Widget'
		,'view-lead-assignment-widget'
		,'Leads'

	SET @IdPermission = SCOPE_IDENTITY()
	SET @ETeamIdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Clearing Center Manager'
				AND IdWebsite = 526
			)

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @ETeamIdRole
		,@IdPermission

	SET @ETeamIdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Clearing Center Consultant'
				AND IdWebsite = 526
			)

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @ETeamIdRole
		,@IdPermission
END