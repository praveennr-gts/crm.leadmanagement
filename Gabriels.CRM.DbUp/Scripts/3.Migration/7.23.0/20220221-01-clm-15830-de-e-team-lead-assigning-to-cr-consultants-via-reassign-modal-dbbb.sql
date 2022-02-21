DECLARE @IdRole INT
	,@IdPermission INT

SET @IdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'City Realty Manager'
		)
SET @IdPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [Key] = 'assign-contact-with-clearing-center-consultant'
		)

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions
		WHERE IdRole = @IdRole
			AND IdPermission = @IdPermission
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @IdRole
		,@IdPermission
END