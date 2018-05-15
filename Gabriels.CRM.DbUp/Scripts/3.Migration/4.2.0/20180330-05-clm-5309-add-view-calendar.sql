INSERT INTO Views(Name)
VALUES('calendarmanager')
INSERT INTO ViewsPermissions(IdView, IdPermission)
VALUES((SELECT IdView FROM Views WHERE Name = 'calendarmanager'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-calendar'))