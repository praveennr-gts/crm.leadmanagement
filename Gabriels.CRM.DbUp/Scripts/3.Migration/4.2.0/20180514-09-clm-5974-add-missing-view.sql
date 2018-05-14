IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'serviceproviderdetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('serviceproviderdetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'serviceproviderdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-service-provider'))
END
