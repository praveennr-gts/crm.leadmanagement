IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'projectdetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('projectdetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'projectdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='pmp-task-admin'))
END

