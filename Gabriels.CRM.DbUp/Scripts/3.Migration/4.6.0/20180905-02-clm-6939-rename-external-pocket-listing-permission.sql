DELETE FROM RolePermissions WHERE IdPermission IN (SELECT IdPermission FROM Permissions WHERE [KEY] = 'manage-account-level-pocket-listing')
DELETE FROM Permissions WHERE [KEY] = 'manage-account-level-pocket-listing'

UPDATE Permissions
SET [Key] = 'manage-account-level-pocket-listing',
	PermissionName = 'Manage Account Level Pocket Listing'
WHERE [Key] = 'add-edit-external-pocket-listing'

SELECT * FROM Permissions WHERE [Key] = 'manage-account-level-pocket-listing'