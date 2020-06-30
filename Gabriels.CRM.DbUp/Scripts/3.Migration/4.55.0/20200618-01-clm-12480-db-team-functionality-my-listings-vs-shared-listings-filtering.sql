UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSharedListings', 'true')
WHERE [Configuration] NOT LIKE '%enableSharedListings%'
GO

IF NOT EXISTS (
		SELECT 1
		FROM [Permissions]
		WHERE [key] LIKE '%view-shared-listings%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[key]
		,[PermissionName]
		,[Category]
		,[IsRoleSpecific]
		)
	SELECT 'view-shared-listings'
		,'View Shared Listings'
		,'Listings'
		,0
END
GO

DECLARE @IdPermission INT
	,@IdSharedListingPermission INT

SET @IdPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [key] LIKE '%view-mylisting%'
		)
SET @IdSharedListingPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [key] LIKE '%view-shared-listings%'
		);

WITH CTE
AS (
	SELECT DISTINCT IdRole
	FROM RolePermissions
	WHERE IdPermission = @IdPermission
	)
	,CTE2
AS (
	SELECT DISTINCT IdRole
	FROM RolePermissions
	WHERE IdPermission = @IdSharedListingPermission
	)
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT IdRole
	,@IdSharedListingPermission
FROM CTE
WHERE IdRole NOT IN (
		SELECT IdRole
		FROM CTE2
		)