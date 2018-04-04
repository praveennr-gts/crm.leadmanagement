ALTER TABLE dbo.AppUser_Contexts ADD
	IsDefault bit NULL
GO
ALTER TABLE dbo.AppUser_Contexts ADD CONSTRAINT
	DF_AppUser_Contexts_IsDefault DEFAULT 0 FOR IsDefault