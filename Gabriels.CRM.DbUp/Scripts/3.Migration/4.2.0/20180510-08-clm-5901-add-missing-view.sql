IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'leaddetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('leaddetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'leaddetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-lead'))
END

