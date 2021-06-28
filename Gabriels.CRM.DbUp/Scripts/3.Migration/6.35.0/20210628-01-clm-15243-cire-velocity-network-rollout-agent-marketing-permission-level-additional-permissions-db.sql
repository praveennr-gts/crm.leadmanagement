IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [key] LIKE '%view-contact-%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[Key]
		,[PermissionName]
		,[Category]
		,[IsRoleSpecific]
		)
	SELECT 'View-Contact-Inquiries'
		,'View Contact Inquiries'
		,'Contact'
		,0
	
	UNION ALL
	
	SELECT 'View-Contact-SavedListings'
		,'View Contact SavedListings'
		,'Contact'
		,0
	
	UNION ALL
	
	SELECT 'View-Contact-SavedSearches'
		,'View Contact SavedSearches'
		,'Contact'
		,0
	
	UNION ALL
	
	SELECT 'View-Contact-ViewedListings'
		,'View Contact ViewedListings'
		,'Contact'
		,0
	
	UNION ALL
	
	SELECT 'View-Contact-ListingsMatch'
		,'View Contact ListingMatch'
		,'Contact'
		,0
	
	UNION ALL
	
	SELECT 'View-Contact-ListingAlerts'
		,'View Contact ListingAlerts'
		,'Contact'
		,0
	
	UNION ALL
	
	SELECT 'View-Contact-Workflows'
		,'View Contact Workflows'
		,'Contact'
		,0
	
	UNION ALL
	
	SELECT 'View-Contact-Buyer-Agent-Matches'
		,'View Contact Buyer Agent Matches'
		,'Contact'
		,0
	
	UNION ALL
	
	SELECT 'View-Contact-Your-Matching-Buyers'
		,'View Contact Your Matching Buyers'
		,'Contact'
		,0
END
GO

DECLARE @IdRole INT
	,@IdPermission INT
	,@IdPermission1 INT
	,@IdPermission2 INT

SET @IdRole = (
		SELECT IdRole
		FROM Roles
		WHERE RoleName = 'Agent - Marketing'
		)
SET @IdPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [Key] = 'View-Contact-ListingsMatch'
		)
SET @IdPermission1 = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [Key] = 'View-Contact-Buyer-Agent-Matches'
		)
SET @IdPermission2 = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [Key] = 'View-Contact-Your-Matching-Buyers'
		)

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions
		WHERE IdRole = @IdRole
			AND IdPermission = @IdPermission
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @IdRole
		,@IdPermission
	
	UNION ALL
	
	SELECT @IdRole
		,@IdPermission1
	
	UNION ALL
	
	SELECT @IdRole
		,@IdPermission2
END