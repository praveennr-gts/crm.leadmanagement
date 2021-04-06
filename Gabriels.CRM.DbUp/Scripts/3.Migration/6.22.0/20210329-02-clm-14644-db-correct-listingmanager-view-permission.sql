UPDATE ViewsPermissions
SET IdPermission = (SELECT IdPermission
					FROM [Permissions]
					WHERE [key] = 'view-listings')
WHERE IdView = (SELECT IdView FROM Views
WHERE name = 'listingmanager')