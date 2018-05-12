IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'projectmanager-aod')
BEGIN
	INSERT INTO Views(Name)
	VALUES('projectmanager-aod')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'projectmanager-aod'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-aod-task'))
END

