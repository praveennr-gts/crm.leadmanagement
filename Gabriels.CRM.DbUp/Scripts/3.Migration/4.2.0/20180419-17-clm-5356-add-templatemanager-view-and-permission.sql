IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'templatemanager')
BEGIN
	INSERT INTO Views(Name)
	VALUES('templatemanager')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'templatemanager'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-template'))
END