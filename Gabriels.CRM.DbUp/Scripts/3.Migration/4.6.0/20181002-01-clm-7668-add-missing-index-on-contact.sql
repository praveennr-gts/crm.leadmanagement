
IF EXISTS (
		SELECT *
		FROM sys.indexes
		WHERE NAME = 'IX_Contact_IdContact_IdAccountGroup_IdAccount_Active_Budget'
			AND object_id = OBJECT_ID('dbo.Contact')
		)
	DROP INDEX IX_Contact_IdContact_IdAccountGroup_IdAccount_Active_Budget ON dbo.Contact
GO

CREATE NONCLUSTERED INDEX IX_Contact_IdContact_IdAccountGroup_IdAccount_Active_Budget ON [dbo].[Contact] (
	[IdAccountGroup]
	,[Active]
	) INCLUDE (
	[IdContact]
	,[IdAccount]
	,[Budget]
	)
