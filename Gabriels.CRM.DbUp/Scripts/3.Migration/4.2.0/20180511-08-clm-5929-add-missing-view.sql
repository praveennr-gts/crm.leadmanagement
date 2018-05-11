IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'projectmanager-aq')
BEGIN
	INSERT INTO Views(Name)
	VALUES('projectmanager-aq')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'projectmanager-aq'),(SELECT IdPermission FROM Permissions WHERE [Key]='aq-approval'))
END

