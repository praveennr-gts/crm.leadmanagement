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
WHERE (
		RoleName LIKE '%agent%'
		OR RoleName LIKE '%Master Admin%'
		)
	AND IdRole NOT IN (
		SELECT IdRole
		FROM RolePermissions
		WHERE IdPermission = @IdPermission
		)
GO

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'enableFollowUpLead', 'true')
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 0
		)
	INSERT INTO Configuration_FollowUpLead (
		IdWebsite
		,Rules
		,DailyRunTime
		,WeeklyRunTime
		,MonthlyRunTime
		)
	SELECT 0
		,'{"hot-30": 14, "warm-40": 30, "cold-50": 180}'
		,'08:00:00.0000000'
		,'08:30:00.0000000'
		,'09:00:00.0000000'