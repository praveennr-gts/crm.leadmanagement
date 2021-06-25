IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-my-drafts-tab'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View My Drafts Tab'
		,'view-my-drafts-tab'
		,'Listing Presentation'
	
	UNION 
	
	SELECT 'View My Drafts Details Button'
		,'view-my-drafts-details-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Edit Button'
		,'view-my-drafts-edit-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Clone Button'
		,'view-my-drafts-clone-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Delete Button'
		,'view-my-drafts-delete-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Details Save As Draft Button'
		,'view-my-drafts-details-save-as-draft-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Details Link Button'
		,'view-my-drafts-details-link-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Details View Proof Button'
		,'view-my-drafts-details-view-proof-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Details View Button'
		,'view-my-drafts-details-view-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Details Download Button'
		,'view-my-drafts-details-download-button'
		,'Listing Presentation'
	
	UNION
	
	SELECT 'View My Drafts Details Save Button'
		,'view-my-drafts-details-save-button'
		,'Listing Presentation'
		
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'view-my-drafts-tab'
		,'view-my-drafts-details-button'
		,'view-my-drafts-edit-button'
		,'view-my-drafts-clone-button'
		,'view-my-drafts-delete-button'
		,'view-my-drafts-details-save-as-draft-button'
		,'view-my-drafts-details-link-button'
		,'view-my-drafts-details-view-proof-button'
		,'view-my-drafts-details-view-button'
		,'view-my-drafts-details-download-button'
		,'view-my-drafts-details-save-button'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 618
	AND R.RoleName = 'FullVelocitySubscriptionAgent'
	AND RP.IdRole IS NULL
GO


