SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[AppUser_Contexts](
	[IdAppUserContext] [int] NOT NULL,
	[IdAppUser] [int] NOT NULL,
	[IdAccountGroup] [int] NOT NULL,
	[IdAccount] [int] NOT NULL,
	[IdAgent] [varchar](50) NULL,
	[Name] [varchar](50) NOT NULL,
	[IsDefault] [bit] NOT NULL,
 CONSTRAINT [PK__AppUser___BEF0DF653C0B9F94] PRIMARY KEY CLUSTERED 
(
	[IdAppUserContext] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [Unique_AppUser_Contexts] UNIQUE NONCLUSTERED 
(
	[IdAppUser] ASC,
	[IdAccount] ASC,
	[IdAccountGroup] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

ALTER TABLE [dbo].[AppUser_Contexts]  WITH CHECK ADD  CONSTRAINT [FK_AppUser_Contexts_IdAppUser] FOREIGN KEY([IdAppUser])
REFERENCES [dbo].[AppUser] ([IdAppUser])
GO

ALTER TABLE [dbo].[AppUser_Contexts] CHECK CONSTRAINT [FK_AppUser_Contexts_IdAppUser]
GO

ALTER TABLE [dbo].[AppUser_Contexts] ADD  CONSTRAINT [DF_AppUser_Contexts_IsDefault]  DEFAULT ((0)) FOR [IsDefault]
GO


