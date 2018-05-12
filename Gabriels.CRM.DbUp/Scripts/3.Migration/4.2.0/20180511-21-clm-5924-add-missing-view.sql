IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'pocketlistingdetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('pocketlistingdetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'pocketlistingdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-pocket-listing'))
END

