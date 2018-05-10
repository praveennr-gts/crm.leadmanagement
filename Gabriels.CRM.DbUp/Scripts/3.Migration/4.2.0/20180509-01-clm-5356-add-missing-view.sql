IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'workflowdetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('workflowdetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'workflowdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-workflows'))
END

