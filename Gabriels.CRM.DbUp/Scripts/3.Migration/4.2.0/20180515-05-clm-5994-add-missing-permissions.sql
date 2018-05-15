IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'customerdetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('customerdetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'customerdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-customer'))
END
