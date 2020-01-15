IF Not Exists(
SELECT Top 1 1  
    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
    WHERE CONSTRAINT_NAME='PK_Contact_ExternalSync')
ALTER TABLE [dbo].[Contact_ExternalSync] ADD  CONSTRAINT [PK_Contact_ExternalSync] PRIMARY KEY CLUSTERED 
(
	[Idcontact] ASC,
	[SyncProviderType] ASC
)