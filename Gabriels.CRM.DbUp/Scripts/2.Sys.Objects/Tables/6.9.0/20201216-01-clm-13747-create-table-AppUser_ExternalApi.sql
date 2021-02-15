SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[AppUser_ExternalApi](
	[IdAppUserExternalApi] [int] IDENTITY(1,1) NOT NULL,
	[IdAppUser] [int] NOT NULL,
	[AuthenticationToken] [varchar](500) NOT NULL,
	[Active] [char](1) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[DateUpdated] [datetime] NULL,
	[DeactivatedDate] [datetime] NULL,
 CONSTRAINT [PK_AppUser_ExternalApi] PRIMARY KEY CLUSTERED 
(
	[IdAppUserExternalApi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[AppUser_ExternalApi]  WITH CHECK ADD  CONSTRAINT [FK_AppUser_ExternalApi_AppUser] FOREIGN KEY([IdAppUser])
REFERENCES [dbo].[AppUser] ([IdAppUser])
ON UPDATE CASCADE
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[AppUser_ExternalApi] CHECK CONSTRAINT [FK_AppUser_ExternalApi_AppUser]
GO
