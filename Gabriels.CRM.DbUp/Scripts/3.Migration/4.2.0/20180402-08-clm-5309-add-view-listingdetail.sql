INSERT INTO Views(Name)
VALUES('listingdetail')
INSERT INTO ViewsPermissions(IdView, IdPermission)
VALUES((SELECT IdView FROM Views WHERE Name = 'listingdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-mls-listing'))