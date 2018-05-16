IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'massemaildetail')
BEGIN
	INSERT INTO Views(Name)
	VALUES('massemaildetail')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'massemaildetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-mass-email-details'))
END
