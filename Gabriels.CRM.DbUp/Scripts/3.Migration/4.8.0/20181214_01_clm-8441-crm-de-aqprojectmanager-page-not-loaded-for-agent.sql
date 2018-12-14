DECLARE @IdPermission INT
	,@IdRole INT

IF EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Default Agent'
			AND Idwebsite = 526
		)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Default Agent'
				AND Idwebsite = 526
			)
	SET @IdPermission = (
			SELECT IdPermission
			FROM Permissions
			WHERE [Key] = 'aq-approval'
			)

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @IdRole
		,@IdPermission
END