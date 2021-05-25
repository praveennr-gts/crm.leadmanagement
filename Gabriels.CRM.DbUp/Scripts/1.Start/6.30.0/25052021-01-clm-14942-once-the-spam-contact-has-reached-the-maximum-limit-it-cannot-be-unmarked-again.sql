

ALTER TABLE SpamEmails
DROP CONSTRAINT PK_spamemails

GO

CREATE CLUSTERED INDEX PK_spamemails ON SpamEmails (
	[IdAccountGroup] ASC
	,[IdAccount] ASC
	,[Email] ASC
	,[IdAppUserContext] ASC
	);