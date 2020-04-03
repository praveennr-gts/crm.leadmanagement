IF OBJECT_ID('AppUser_Contexts_Accounts') IS NULL
BEGIN
	CREATE TABLE AppUser_Contexts_Accounts (
		[IdAppUserContext] INT NOT NULL
		,[IdAccountGroup] INT NOT NULL
		,[IdAccount] INT NOT NULL
		,[IdAgent] VARCHAR(50) NULL
		,[AccountHierarchy] NVARCHAR(400)
		)

	ALTER TABLE AppUser_Contexts_Accounts ADD CONSTRAINT FK_AppUser_Contexts_Accounts_IdAppUserContext FOREIGN KEY (IdAppUserContext) REFERENCES AppUser_Contexts (IdAppUserContext)
END
GO
