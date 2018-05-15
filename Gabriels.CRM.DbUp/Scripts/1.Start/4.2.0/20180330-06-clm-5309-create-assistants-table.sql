SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[AOD_Assistants](
	[IdAssistant] [int] IDENTITY(1,1) NOT NULL,
	[IdAppUser] [int] NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
 CONSTRAINT [PK_AOD_Assistants] PRIMARY KEY CLUSTERED 
(
	[IdAssistant] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[AOD_Assistants]  WITH CHECK ADD  CONSTRAINT [FK_AOD_Assistants_AppUser] FOREIGN KEY([IdAppUser])
REFERENCES [dbo].[AppUser] ([IdAppUser])
GO

ALTER TABLE [dbo].[AOD_Assistants] CHECK CONSTRAINT [FK_AOD_Assistants_AppUser]
GO

ALTER TABLE [dbo].[AOD_Assistants] ADD  CONSTRAINT [DF_AOD_Assistants_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO

