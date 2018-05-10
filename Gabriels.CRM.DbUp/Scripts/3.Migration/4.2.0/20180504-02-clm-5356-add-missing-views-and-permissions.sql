IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'contactdetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('contactdetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'contactdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-contact'))
END

