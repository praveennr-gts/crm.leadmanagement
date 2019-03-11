UPDATE AppUser
SET FollowUpSMS = 1
	,FollowUpEmail = 1
	,FollowUpCalendar = 1
GO

IF NOT EXISTS (
		SELECT 1
		FROM Permissions
		WHERE [Key] = 'view-followup-lead'
		)
	INSERT INTO Permissions (
		[Key]
		,PermissionName
		,Category
		)
	VALUES (
		'view-followup-lead'
		,'View FollowUp Lead'
		,'Leads'
		)
GO

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [Key] = 'view-followup-lead'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT idrole
	,@IdPermission
FROM Roles
WHERE RoleName LIKE '%agent%'
	AND IdRole NOT IN (
		SELECT IdRole
		FROM RolePermissions
		WHERE IdPermission = @IdPermission
		)