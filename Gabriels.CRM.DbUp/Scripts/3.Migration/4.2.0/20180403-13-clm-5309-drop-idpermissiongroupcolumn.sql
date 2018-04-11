ALTER TABLE dbo.AppUser
	DROP CONSTRAINT DF_AppUser_IdPermissionGroup
GO
ALTER TABLE dbo.AppUser
	DROP COLUMN IdPermissionGroup
GO