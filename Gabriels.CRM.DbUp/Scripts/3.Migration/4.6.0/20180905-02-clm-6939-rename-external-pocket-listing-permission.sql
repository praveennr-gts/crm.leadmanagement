UPDATE Permissions
SET [Key] = 'manage-account-level-pocket-listing',
	PermissionName = 'Manage Account Level Pocket Listing'
WHERE [Key] = 'add-edit-external-pocket-listing'

SELECT * FROM Permissions WHERE [Key] = 'manage-account-level-pocket-listing'