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

GO

	DECLARE @IdPermission INT

	SELECT @IdPermission = IdPermission
	FROM Permissions
	WHERE [Key] = 'view-followup-lead'

	DELETE FROM RolePermissions WHERE IdPermission = @IdPermission
	
	DECLARE @IdRole INT

	IF(NOT EXISTS(SELECT * FROM Roles WHERE RoleName = 'View Followup Lead'))
	BEGIN
		INSERT INTO Roles(RoleName, IdWebsite)
		VALUES('View Followup Lead', 0)
	END

	SET @IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'View Followup Lead')

	INSERT INTO RolePermissions(IdRole, IdPermission)
	VALUES(@IdRole, @IdPermission)
	
	IF(DB_NAME() = 'CRM_DEV')
	BEGIN
		INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
		SELECT TOP 1 AC.IdAppUserContext, @IdRole FROM AppUser_Contexts AC INNER JOIN AppUser_Context_Roles ACR
		ON AC.IdAppUserContext = ACR.IdAppUserContext
		WHERE AC.Name LIKE '%master%'
	END	
	
	IF(DB_NAME() = 'CRM_GTS')
	BEGIN
		DECLARE @IdAppUser INT
		
		SET @IdAppUser = (SELECT IdAppUser FROM AppUser WHERE Email = 'tmorgan@gabriels.net')
		
		IF(@IdAppUser IS NOT NULL)
		BEGIN
			IF(NOT EXISTS(SELECT * FROM AppUser_Context_Roles WHERE IdRole = @IdRole))
			BEGIN
				INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
				SELECT TOP 1 IdAppUserContext, @IdRole FROM AppUser_Contexts WHERE IdAppUser = @IdAppUser
			END
		END
	END
