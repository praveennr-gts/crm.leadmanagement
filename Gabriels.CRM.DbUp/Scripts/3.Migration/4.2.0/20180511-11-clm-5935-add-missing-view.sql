IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'projectmanager-ae')
BEGIN
	INSERT INTO Views(Name)
	VALUES('projectmanager-ae')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'projectmanager-ae'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-ae-task'))
END

IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'dealdetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('dealdetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'dealdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-lead'))
END


