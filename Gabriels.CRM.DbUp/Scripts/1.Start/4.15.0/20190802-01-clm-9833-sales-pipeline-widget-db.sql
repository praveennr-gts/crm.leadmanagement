UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableSalesPipelineWidget', 'true')
FROM Configuration_Feature A


DECLARE @IdPermission INT

IF NOT EXISTS (
		SELECT *
		FROM [Permissions]
		WHERE [Key] LIKE '%view-sales-pipeline-widget%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		)
	SELECT 'View Sales Pipeline Widget'
		,'view-sales-pipeline-widget'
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
			AND TABLE_NAME = 'Configuration_SalesPipelineWidget'
		)
BEGIN
	CREATE TABLE Configuration_SalesPipelineWidget(
		IdWebsite INT
		,[Configuration] VARCHAR(500)
		,DateCreated DATETIME
		,DateUpdated DATETIME
		)
END


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SalesPipelineWidget
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_SalesPipelineWidget(
		IdWebsite
		,[Configuration]
		,DateCreated
		,DateUpdated
		)
	SELECT 0
		,'{"type":"salesPipelineWidget","title":"","timeline": ["HalfYear"],"tabs": [{ "type":"sales", "title": "Sales" },{ "type":"rentals", "title": "Rentals" }]}'
		,GETDATE()
		,GETDATE()
END
