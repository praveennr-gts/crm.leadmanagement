DECLARE @IdPermission INT
	,@ClearingCenterManager INT
	,@CityRealtyManager INT

SET @IdPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [Key] LIKE '%view-all-notes%'
		)
SET @ClearingCenterManager = (
		SELECT IdRole
		FROM Roles
		WHERE RoleName = 'Clearing Center Manager'
			AND idwebsite = 526
		)
SET @CityRealtyManager = (
		SELECT IdRole
		FROM Roles
		WHERE RoleName = 'City Realty Manager'
			AND idwebsite = 526
		)

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions
		WHERE IdPermission = @IdPermission
			AND IdRole = @ClearingCenterManager
		)
BEGIN
	INSERT INTO RolePermissions (
		Idrole
		,IdPermission
		)
	SELECT @ClearingCenterManager
		,@IdPermission
END

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions
		WHERE IdPermission = @IdPermission
			AND IdRole = @CityRealtyManager
		)
BEGIN
	INSERT INTO RolePermissions (
		Idrole
		,IdPermission
		)
	SELECT @CityRealtyManager
		,@IdPermission
END