IF NOT EXISTS (
		SELECT 1
		FROM [Permissions]
		WHERE [Key] = 'send-email-contact'
		)
BEGIN
	DECLARE @IdPermission INT
		,@SendEmailPermission INT

	SET @SendEmailPermission = (
			SELECT IdPermission
			FROM [Permissions]
			WHERE [Key] = 'send-email'
			)

	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		,[IsRoleSpecific]
		)
	SELECT 'Send Email Contact'
		,'send-email-contact'
		,'Contacts'
		,0

	SET @IdPermission = SCOPE_IDENTITY()

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT DISTINCT IdRole
		,@IdPermission
	FROM RolePermissions
	WHERE IdPermission = @SendEmailPermission
END