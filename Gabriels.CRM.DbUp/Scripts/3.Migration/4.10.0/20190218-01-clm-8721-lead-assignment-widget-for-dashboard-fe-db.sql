IF NOT EXISTS (
		SELECT *
		FROM Configuration_Feature
		WHERE IdAccountGroup = 526
			AND Configuration LIKE '%enableLeadAssignmentWidget%'
		)
BEGIN
	UPDATE Configuration_Feature
	SET Configuration = REPLACE(Configuration, '}', '')
	WHERE IdAccountGroup = 526

	UPDATE Configuration_Feature
	SET Configuration = Configuration + ',"enableLeadAssignmentWidget":true}'
	WHERE IdAccountGroup = 526
END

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
			WHERE RoleName = 'E-team member'
				AND IdWebsite = 526
			)

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @ETeamIdRole
		,@IdPermission
END