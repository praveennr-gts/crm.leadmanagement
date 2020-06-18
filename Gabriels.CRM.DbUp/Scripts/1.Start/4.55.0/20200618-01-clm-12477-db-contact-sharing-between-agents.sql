IF OBJECT_ID('Contact_Users') IS NULL
Begin

CREATE TABLE [dbo].[Contact_Users](
	[IdContact] [int] NOT NULL,
	[SharedIdAppUser] [int] NOT NULL
) ON [PRIMARY]


ALTER TABLE [dbo].[Contact_Users]  WITH CHECK ADD  CONSTRAINT [Contact_Users_SharedIdAppUser_FK] FOREIGN KEY([SharedIdAppUser])
REFERENCES [dbo].[AppUser] ([IdAppUser])


ALTER TABLE [dbo].[Contact_Users]  WITH CHECK ADD  CONSTRAINT [EmailTemplate_Users_IdContact_FK] FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])

END






