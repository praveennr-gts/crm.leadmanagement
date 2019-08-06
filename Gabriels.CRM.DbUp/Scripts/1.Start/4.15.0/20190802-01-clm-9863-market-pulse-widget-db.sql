UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableMarketPulseWidget', 'true')
FROM Configuration_Feature A


DECLARE @IdPermission INT

IF NOT EXISTS (
		SELECT *
		FROM [Permissions]
		WHERE [Key] LIKE '%view-market-pulse-widget%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		)
	SELECT 'View Market Pulse Widget'
		,'view-market-pulse-widget'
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
			AND TABLE_NAME = 'Configuration_MarketPulseWidget'
		)
BEGIN
	CREATE TABLE Configuration_MarketPulseWidget(
		IdWebsite INT
		,[Configuration] VARCHAR(500)
		,DateCreated DATETIME
		,DateUpdated DATETIME
		)
END


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_MarketPulseWidget
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_MarketPulseWidget (
		IdWebsite
		,[Configuration]
		,DateCreated
		,DateUpdated
		)
	SELECT 0
		,'{"type":"marketingPulseWidget","title": "Market Pulse"}'
		,GETDATE()
		,GETDATE()
END
