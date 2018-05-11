IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'projectmanager-ae')
BEGIN
	INSERT INTO Views(Name)
	VALUES('projectmanager-ae')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'projectmanager-ae'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-ae-task'))
END

