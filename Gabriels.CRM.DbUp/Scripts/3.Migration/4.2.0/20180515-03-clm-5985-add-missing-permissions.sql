IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'campaigndetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('campaigndetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'campaigndetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-listing-alert'))
END
