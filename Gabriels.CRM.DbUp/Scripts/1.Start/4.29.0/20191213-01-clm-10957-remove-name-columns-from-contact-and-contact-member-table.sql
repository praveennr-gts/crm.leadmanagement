IF EXISTS (
		SELECT *
		FROM sys.default_constraints
		WHERE parent_object_id = OBJECT_ID('dbo.Contact')
			AND name = 'DF_Contact_Name'
		)
BEGIN
	ALTER TABLE Contact

	DROP CONSTRAINT DF_Contact_Name
END
GO

IF EXISTS (
		SELECT *
		FROM sys.indexes
		WHERE name = 'IDX_Contact_IdAccountIdAccountGroupActive'
			AND object_id = OBJECT_ID('dbo.Contact')
		)
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_Contact_IdAccountIdAccountGroupActive] ON [dbo].[Contact] (
		[IdAccount] ASC
		,[IdAccountGroup] ASC
		,[Active] ASC
		) INCLUDE (
		[IdContact]
		,[IdContactGroup]
		,[IdAgent]
		,[Email]
		,[Phone]
		,[ExtraInfo]
		,[DateCreated]
		,[SubscribedToEmails]
		,[FirstName]
		,[LastName]
		,[Title]
		,[IdParentContact]
		)
		WITH (DROP_EXISTING = ON) ON [PRIMARY]
END
GO

IF EXISTS (
		SELECT *
		FROM sys.indexes
		WHERE name = 'IDX_Contact_IdParentAccountActive'
			AND object_id = OBJECT_ID('dbo.Contact')
		)
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_Contact_IdParentAccountActive] ON [dbo].[Contact] (
		[IdParentContact] ASC
		,[Active] ASC
		) INCLUDE (
		[IdContact]
		,[IdContactGroup]
		,[IdAgent]
		,[Email]
		,[Phone]
		,[ExtraInfo]
		,[DateCreated]
		,[SubscribedToEmails]
		,[FirstName]
		,[LastName]
		,[Title]
		,[IdAccountGroup]
		,[IdAccount]
		)
		WITH (DROP_EXISTING = ON) ON [PRIMARY]
END
GO

IF EXISTS (
		SELECT *
		FROM sys.indexes
		WHERE name = 'IDX_Contacts_IdAccount_IdAccountGroup_Active'
			AND object_id = OBJECT_ID('dbo.Contact')
		)
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_Contacts_IdAccount_IdAccountGroup_Active] ON [dbo].[Contact] (
		[IdAccount] ASC
		,[IdAccountGroup] ASC
		,[Active] ASC
		) INCLUDE (
		[IdContact]
		,[IdContactGroup]
		,[IdAgent]
		,[Email]
		,[Phone]
		,[DateCreated]
		,[IdParentContact]
		,[FirstName]
		,[LastName]
		)
		WITH (DROP_EXISTING = ON) ON [PRIMARY]
END
GO

IF EXISTS (
		SELECT *
		FROM sys.indexes
		WHERE name = 'IDX_Contact_IdAccountGroup_Active_MultipleInclusion'
			AND object_id = OBJECT_ID('dbo.Contact')
		)
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_Contact_IdAccountGroup_Active_MultipleInclusion] ON [dbo].[Contact] (
		[IdAccountGroup] ASC
		,[Active] ASC
		) INCLUDE (
		[IdContact]
		,[IdContactGroup]
		,[IdAgent]
		,[IdAccount]
		,[DateCreated]
		,[SubscribedToEmails]
		,[IdCompany]
		,[FirstName]
		,[LastName]
		)
		WITH (DROP_EXISTING = ON) ON [PRIMARY]
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'Name'
		)
BEGIN
	ALTER TABLE dbo.Contact

	DROP COLUMN [Name];
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactFamilyMembers'
			AND COLUMN_NAME = 'Name'
		)
BEGIN
	ALTER TABLE dbo.ContactFamilyMembers

	DROP COLUMN [Name];
END
GO