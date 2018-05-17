DELETE FROM ViewsPermissions
WHERE IdView IN (SELECT TOP 1 IdView FROM Views WHERE Name ='media')
	
DELETE FROM Views WHERE Name ='media'