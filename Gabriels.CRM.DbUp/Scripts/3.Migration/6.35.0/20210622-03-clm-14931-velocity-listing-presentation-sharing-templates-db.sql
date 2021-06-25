IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [permissions]
		WHERE [Key] = 'view-my-presentation-share-button'
		)
BEGIN
	INSERT INTO [permissions] (
		[Key]
		,[PermissionName]
		,Category
		,IsRoleSpecific
		)
	SELECT 'view-my-presentation-share-button'
		,'View My Presentation Share Button'
		,'Listing Presentation'
		,0
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [permissions]
		WHERE [Key] = 'view-template-presentations-share-button'
		)
BEGIN
	INSERT INTO [permissions] (
		[Key]
		,[PermissionName]
		,Category
		,IsRoleSpecific
		)
	SELECT 'view-template-presentations-share-button'
		,'View Template Presentations Share Button'
		,'Listing Presentation'
		,0
END
GO

DECLARE @MyPresentation_Permission INT
	,@TemplatePresentation_Permission INT
	,@IdRole INT

SET @MyPresentation_Permission = (
		SELECT IdPermission
		FROM [permissions]
		WHERE [Key] = 'view-my-presentation-share-button'
		)
SET @TemplatePresentation_Permission = (
		SELECT IdPermission
		FROM [permissions]
		WHERE [Key] = 'view-template-presentations-share-button'
		)
SET @IdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 618
			AND RoleName = 'FullVelocitySubscriptionAgent'
		)
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions
		WHERE IdRole = @IdRole AND IdPermission = @MyPresentation_Permission
		)
BEGIN
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT @IdRole
	,@MyPresentation_Permission
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions
		WHERE IdRole = @IdRole AND IdPermission = @TemplatePresentation_Permission
		)
BEGIN
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT @IdRole
	,@TemplatePresentation_Permission
END