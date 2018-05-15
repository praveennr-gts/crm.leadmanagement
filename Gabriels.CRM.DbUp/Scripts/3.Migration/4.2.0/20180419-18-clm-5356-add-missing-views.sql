IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'templatedetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('templatedetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'templatedetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-template'))
END

IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'thememanager')
BEGIN
	INSERT INTO Views(Name)
	VALUES('thememanager')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'thememanager'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-template'))
END