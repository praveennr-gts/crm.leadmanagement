UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableDuplicatedContactsNotificationWidget', 'true')
FROM Configuration_Feature A


DECLARE @IdPermission INT

IF NOT EXISTS (
		SELECT *
		FROM [Permissions]
		WHERE [Key] LIKE '%view-duplicated-contacts-notification-widget%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		)
	SELECT 'View Duplicated Contacts Notification Widget'
		,'view-duplicated-contacts-notification-widget'
		,'Settings Users'

	SET @IdPermission = SCOPE_IDENTITY()

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT IdRole
		,@IdPermission
	FROM Roles
END


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Configuration_DuplicatedContactsNotificationWidget'
		)
BEGIN
	CREATE TABLE Configuration_DuplicatedContactsNotificationWidget(
		IdWebsite INT
		,[Configuration] VARCHAR(500)
		,DateCreated DATETIME
		,DateUpdated DATETIME
		)
END


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DuplicatedContactsNotificationWidget
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_DuplicatedContactsNotificationWidget (
		IdWebsite
		,[Configuration]
		,DateCreated
		,DateUpdated
		)
	SELECT 0
		,'{"type":"duplicatedContactsNotificationWidget"}'
		,GETDATE()
		,GETDATE()
END


