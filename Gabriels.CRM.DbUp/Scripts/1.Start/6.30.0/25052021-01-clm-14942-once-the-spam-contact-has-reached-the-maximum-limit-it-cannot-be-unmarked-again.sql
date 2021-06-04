
IF EXISTS(select * from sys.indexes where name='PK_spamemails')
DROP INDEX [PK_spamemails] ON [dbo].[SpamEmails] WITH ( ONLINE = OFF )
GO
CREATE UNIQUE  CLUSTERED INDEX PK_spamemails ON SpamEmails (
	[IdAccountGroup] ASC
	,[IdAccount] ASC
	,[Email] ASC
	,[IdAppUserContext] ASC
	);