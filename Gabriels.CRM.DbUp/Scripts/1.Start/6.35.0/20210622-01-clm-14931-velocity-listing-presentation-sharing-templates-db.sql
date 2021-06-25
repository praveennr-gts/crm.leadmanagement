IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'TemplateShare'
			)
		)
BEGIN
	CREATE TABLE [dbo].[TemplateShare] (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[IdAppUserContext] [int] NOT NULL
		,[IdTemplate] [int] NOT NULL
		,[IdRegion] [int] NULL
		,[IdAccount] [int] NULL
		,[IdRole] [int] NULL
		)
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Template_Users'
			)
		)
BEGIN
	CREATE TABLE [dbo].[Template_Users] (
		[IdTemplate] [int] NULL
		,[IdAppUser] [int] NULL
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Templates'
			AND COLUMN_NAME = 'IdAccount'
		)
BEGIN
	ALTER TABLE [dbo].[Templates] ADD [IdAccount] INT 
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Templates'
			AND COLUMN_NAME = 'IdAccountGroup'
		)
BEGIN
	ALTER TABLE [dbo].[Templates] ADD [IdAccountGroup] INT 
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Templates'
			AND COLUMN_NAME = 'IdAgent'
		)
BEGIN
	ALTER TABLE [dbo].[Templates] ADD [IdAgent] NVARCHAR(50) 
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Templates'
			AND COLUMN_NAME = 'IsShared'
		)
BEGIN
	ALTER TABLE [dbo].[Templates] ADD [IsShared] BIT
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Templates'
			AND COLUMN_NAME = 'AccountHierarchy'
		)
BEGIN
	ALTER TABLE [dbo].[Templates] ADD [AccountHierarchy] [nvarchar](200)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Templates'
			AND COLUMN_NAME = 'Active'
		)
BEGIN
	ALTER TABLE [dbo].[Templates] ADD [Active] [char](1)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM SYS.OBJECTS
		WHERE TYPE = 'F'
			AND NAME = 'Template_Users_IdAppUser_FK'
		)
BEGIN
	ALTER TABLE [dbo].[Template_Users]
		WITH CHECK ADD CONSTRAINT [Template_Users_IdAppUser_FK] FOREIGN KEY ([IdAppUser]) REFERENCES [dbo].[AppUser]([IdAppUser])

	ALTER TABLE [dbo].[Template_Users] CHECK CONSTRAINT [Template_Users_IdAppUser_FK]
END
GO

IF NOT EXISTS (
		SELECT *
		FROM SYS.OBJECTS
		WHERE TYPE = 'F'
			AND NAME = 'Template_Users_IdTemplate_FK'
		)
BEGIN
	ALTER TABLE [dbo].[Template_Users]
		WITH CHECK ADD CONSTRAINT [Template_Users_IdTemplate_FK] FOREIGN KEY ([IdTemplate]) REFERENCES [dbo].[Templates]([IdTemplate])

	ALTER TABLE [dbo].[Template_Users] CHECK CONSTRAINT [Template_Users_IdTemplate_FK]
END
GO

