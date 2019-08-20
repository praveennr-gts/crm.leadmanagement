DECLARE @IdPermission INT

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewsWidget', 'true')
FROM Configuration_Feature A

IF NOT EXISTS (
		SELECT *
		FROM [Permissions]
		WHERE [Key] LIKE '%view-news-widget%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		)
	SELECT 'View News Widget'
		,'view-news-widget'
		,'Settings Users'

	SET @IdPermission = SCOPE_IDENTITY()

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT IdRole
		,@IdPermission
	FROM Roles
	WHERE RoleName LIKE '%agent%'
END

IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Configuration_NewsWidget'
		)
BEGIN
	CREATE TABLE Configuration_NewsWidget (
		IdWebsite INT
		,Configuration VARCHAR(500)
		,DateCreated DATETIME
		,DateUpdated DATETIME
		)
END

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_NewsWidget
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_NewsWidget (
		IdWebsite
		,Configuration
		,DateCreated
		,DateUpdated
		)
	SELECT 0
		,'{"type":"newsWidget","title": "News","showTotal": true,"pageSize": 10}'
		,GETDATE()
		,GETDATE()
END